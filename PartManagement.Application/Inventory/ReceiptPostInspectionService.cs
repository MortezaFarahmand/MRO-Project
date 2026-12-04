using _0_Framework.Application;
using Microsoft.EntityFrameworkCore;
using PartManagement.Application.Contracts.Inventory.Receipt;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.InventoryAgg.ReceiptAgg;
using PartManagement.Domain.InventoryAgg.ReceiptAgg.Enum;
using PartManagement.Domain.InventoryAgg.ReceivingInspectionAgg;
using PartManagement.Domain.InventoryAgg.ReceivingInspectionAgg.Enum;
using PartManagement.Domain.InventoryAgg.StockMovementAgg;
using PartManagement.Domain.Stock.StoreAgg;
using PartManagement.Domain.StockAgg.StoreAgg;
using PartManagement.Domain.StockAgg.StoreAgg.Enum;
using System.Linq;

namespace PartManagement.Application.Inventory
{
    public class ReceiptPostInspectionService : IReceiptPostInspectionService
    {
        private readonly IReceivingInspectionResultRepository _inspectionRepository;
        private readonly IReceiptRepository _receiptRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly IStoreZoneRepository _zoneRepository;
        private readonly IInventoryItemRepository _inventoryItemRepository;
        private readonly IStockMovementRepository _movementRepository;
        private readonly IAuthHelper _authHelper;
        private readonly IDocumentNumberGenerator _numberGenerator; // اگر داری

        public ReceiptPostInspectionService(
            IReceivingInspectionResultRepository inspectionRepository,
            IReceiptRepository receiptRepository,
            IStoreRepository storeRepository,
            IStoreZoneRepository zoneRepository,
            IInventoryItemRepository inventoryItemRepository,
            IStockMovementRepository movementRepository,
            IAuthHelper authHelper,
            IDocumentNumberGenerator numberGenerator)
        {
            _inspectionRepository = inspectionRepository;
            _receiptRepository = receiptRepository;
            _storeRepository = storeRepository;
            _zoneRepository = zoneRepository;
            _inventoryItemRepository = inventoryItemRepository;
            _movementRepository = movementRepository;
            _authHelper = authHelper;
            _numberGenerator = numberGenerator;
        }

        public OperationResult OnInspectionApproved(long inspectionResultId)
        {
            var result = new OperationResult();
            var inspection = _inspectionRepository.GetWithChecks(inspectionResultId);
            if (inspection == null)
                return result.Failed("بازرسی یافت نشد.");

            if (inspection.Status != InspectionStatus.Approved && !inspection.IsOverridden)
                return result.Failed("بازرسی در وضعیت پذیرش نیست.");

            if (!inspection.ReceiptLineId.HasValue)
                return result.Failed("این بازرسی به خط ورود متصل نیست.");

            var receipt = _receiptRepository.GetWithLines(inspection.ReceiptId);
            if (receipt == null)
                return result.Failed("سند ورود یافت نشد.");

            var line = receipt.Lines.FirstOrDefault(x => x.Id == inspection.ReceiptLineId.Value);
            if (line == null)
                return result.Failed("خط ورود یافت نشد.");

            if (line.Status == ReceiptLineStatus.Accepted)
                return result.Succeeded("قبلاً پذیرفته شده است.");

            var store = _storeRepository.GetWithDetails(receipt.StoreId)
            ?? _storeRepository.Get(receipt.StoreId);

            if (store == null)
                return result.Failed("انبار سند یافت نشد.");

            long? holdZoneId = store.ReceivingPolicy?.DefaultReceivingHoldZoneId
                               ?? _zoneRepository.GetReceivingHoldZone(receipt.StoreId)?.Id;

            // سطح اجبار چیدمان بعد از ورود
            var putawayEnforcement = store.ReceivingPolicy?.PutawayAfterReceipt
                                     ?? PutawayEnforcement.Optional; // یا enum فعلی‌ات

            long? inventoryItemId = line.InventoryItemId;
            var qty = line.QtyExpected; // فاز ۱: کل مقدار مورد انتظار؛ بعداً می‌توان از command گرفت

            //var partExists = _partRepository.Exists(line.PartId); // یا Get
            //if (!partExists)
            //    return result.Failed($"پارت با Id={line.PartId} در سیستم وجود ندارد.");

            // ---- InventoryItem (سریال‌دار) ----
            if (!string.IsNullOrWhiteSpace(line.SerialNumber) && inventoryItemId == null)
            {
                try
                {
                    // نام فکتوری واقعی InventoryItem را با کد خودت یکی کن
                    var item = InventoryItem.CreateSerialized(
                    line.PartId,
                    line.SerialNumber,
                    receipt.StoreId,
                    receipt.OrganizationId,
                    manufactureDate: null,
                    expireDate: null,
                    _authHelper.CurrentAccountId());

                    if (putawayEnforcement != PutawayEnforcement.Off)
                        item.MarkNeedsPutaway(true);

                    if (holdZoneId.HasValue)
                        item.MoveToZone(holdZoneId);

                    item.SetInspectionStatus(InspectionStatus.Approved);

                    _inventoryItemRepository.Create(item);
                    _inventoryItemRepository.SaveChanges();
                    inventoryItemId = item.Id;
                }
                catch (DbUpdateException ex)
                {
                    return result.Failed("ثبت موجودی ناموفق: PartId یا محدودیت دیتابیس. " + ex.InnerException?.Message);
                }
            }
            // ---- Batch / lot (غیرسریال) ----
            else if (inventoryItemId == null
                     && string.IsNullOrWhiteSpace(line.SerialNumber)
                     && (!string.IsNullOrWhiteSpace(line.BatchNumber) || qty > 0))
            {
                try
                {
                    var item = InventoryItem.CreateBatch(
                    line.PartId,
                    line.BatchNumber ?? string.Empty,
                    qty > 0 ? qty : 1,
                    receipt.StoreId,
                    receipt.OrganizationId,
                    manufactureDate: null,
                    expireDate: null,
                    _authHelper.CurrentAccountId());

                    if (putawayEnforcement != PutawayEnforcement.Off)
                        item.MarkNeedsPutaway(true);

                    if (holdZoneId.HasValue)
                        item.MoveToZone(holdZoneId);

                    item.SetInspectionStatus(InspectionStatus.Approved);

                    _inventoryItemRepository.Create(item);
                    _inventoryItemRepository.SaveChanges();
                    inventoryItemId = item.Id;
                }
                catch (DbUpdateException ex)
                {
                    return result.Failed("ثبت موجودی ناموفق: PartId یا محدودیت دیتابیس. " + ex.InnerException?.Message);
                }
            }

            // ---- پذیرش خط ----
            var allowOver = _authHelper.CurrentAccountIsAdmin()
                            || _authHelper.CurrentAccountIsOrganizationAdmin();

            try
            {
                receipt.AcceptLine(
                    line.Id,
                    qty,
                    holdZoneId,
                    inventoryItemId,
                    _authHelper.CurrentAccountId(),
                    allowOver);
            }
            catch (System.Exception ex)
            {
                return result.Failed(ex.Message);
            }

            // ---- StockMovement Receipt ----
            var movementNumber = _numberGenerator != null
                ? _numberGenerator.Next("SM", _authHelper.CurrentAccountOrganizationId())
                : $"SM-{System.DateTime.UtcNow:yyyyMMddHHmmss}";

            var movement = StockMovement.CreateReceipt(
                movementNumber,
                line.PartId,
                receipt.StoreId,
                qty,
                line.SerialNumber,
                line.BatchNumber,
                inventoryItemId,
                receipt.OrganizationId,
                relatedDocumentId: receipt.Id,
                relatedDocumentType: "Receipt",
                note: $"Receiving inspection #{inspection.Id}",
                createdBy: _authHelper.CurrentAccountId());

            _movementRepository.Create(movement);

            if (inventoryItemId.HasValue)
                inspection.LinkInventoryItem(inventoryItemId.Value);

            _inspectionRepository.SaveChanges();
            _receiptRepository.SaveChanges();
            _movementRepository.SaveChanges();

            return result.Succeeded("پذیرش ورود و ثبت موجودی انجام شد.");
        }

        public OperationResult OnInspectionRejected(long inspectionResultId)
        {
            var result = new OperationResult();
            var inspection = _inspectionRepository.GetWithChecks(inspectionResultId);
            if (inspection == null)
                return result.Failed("بازرسی یافت نشد.");

            if (!inspection.ReceiptLineId.HasValue)
                return result.Succeeded(); // چیزی برای رد خط نیست

            var receipt = _receiptRepository.GetWithLines(inspection.ReceiptId);
            if (receipt == null)
                return result.Failed("سند ورود یافت نشد.");

            var line = receipt.Lines.FirstOrDefault(x => x.Id == inspection.ReceiptLineId.Value);
            if (line == null || line.Status == ReceiptLineStatus.Rejected)
                return result.Succeeded();

            try
            {
                receipt.RejectLine(
                    line.Id,
                    inspection.Notes ?? "Rejected by inspection",
                    _authHelper.CurrentAccountId());
                _receiptRepository.SaveChanges();
            }
            catch (System.Exception ex)
            {
                return result.Failed(ex.Message);
            }

            return result.Succeeded("خط ورود رد شد.");
        }
    }
}