using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.Adjustment;
using PartManagement.Application.Contracts.Inventory.Adjustment.Commands;
using PartManagement.Application.Contracts.Inventory.Adjustment.DTOs;
using PartManagement.Domain.InventoryAgg.AdjustmentAgg;
using PartManagement.Domain.InventoryAgg.AdjustmentAgg.Enum;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.InventoryAgg.StockMovementAgg;
using System.Security.Cryptography.Xml;

namespace PartManagement.Application.Inventory
{
    public class StockAdjustmentApplication : IStockAdjustmentApplication
    {
        private readonly IStockAdjustmentRepository _adjustmentRepository;
        private readonly IInventoryItemRepository _itemRepository;
        private readonly IStockMovementRepository _movementRepository;
        private readonly IAuthHelper _authHelper;
        private readonly IDocumentNumberGenerator _documentNumberGenerator;

        public StockAdjustmentApplication(
            IStockAdjustmentRepository adjustmentRepository,
            IInventoryItemRepository itemRepository,
            IStockMovementRepository movementRepository,
            IAuthHelper authHelper,
            IDocumentNumberGenerator documentNumberGenerator)
        {
            _adjustmentRepository = adjustmentRepository;
            _itemRepository = itemRepository;
            _movementRepository = movementRepository;
            _authHelper = authHelper;
            _documentNumberGenerator = documentNumberGenerator;
        }

        public OperationResult Create(CreateAdjustmentCommand command)
        {
            var result = new OperationResult();
            if (command.Lines == null || !command.Lines.Any())
                return result.Failed("حداقل یک خط لازم است.");

            try
            {
                var userId = _authHelper.CurrentAccountId();
                var orgId = _authHelper.CurrentAccountOrganizationId() ?? 0;
                var number = _documentNumberGenerator.Next("AJ", _authHelper.CurrentAccountOrganizationId());

                var adj = StockAdjustment.Create(
                    number, orgId, command.StoreId, command.Reason, command.Note);

                foreach (var line in command.Lines)
                {
                    var item = _itemRepository.Get(line.InventoryItemId);
                    if (item == null)
                        return result.Failed($"موجودی {line.InventoryItemId} یافت نشد.");
                    if (item.StoreId != command.StoreId)
                        return result.Failed("قلم متعلق به این انبار نیست.");

                    var before = item.Quantity ?? 0;
                    adj.AddLine(StockAdjustmentLine.Create(
                        item.Id, item.PartId, before, line.QuantityAfter,
                        item.SerialNumber ?? "", item.BatchNumber ?? ""));
                }

                _adjustmentRepository.Create(adj);
                _adjustmentRepository.SaveChanges();
                return result.Succeeded("پیش‌نویس اصلاح موجودی ثبت شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Confirm(ConfirmAdjustmentCommand command)
        {
            var result = new OperationResult();
            var adj = _adjustmentRepository.GetWithLines(command.AdjustmentId);
            if (adj == null)
                return result.Failed("سند یافت نشد.");

            try
            {
                var userId = _authHelper.CurrentAccountId();
                adj.Confirm(userId);

                foreach (var line in adj.Lines)
                {
                    var item = _itemRepository.Get(line.InventoryItemId);
                    if (item == null)
                        return result.Failed("موجودی یافت نشد.");

                    item.AdjustQuantity(line.QuantityAfter);
                    var number = $"{adj.Number}-{line.InventoryItemId}";

                    var movement = StockMovement.CreateAdjustment(
                        number,
                        line.PartId,
                        adj.StoreId,
                        Math.Abs(line.QuantityDelta),
                        line.SerialNumber,
                        line.BatchNumber,
                        line.InventoryItemId,
                        adj.OrganizationId,
                        adj.Id,
                        "StockAdjustment",
                        $"Adj: Qty.Before={line.QuantityBefore} → Qty.After={line.QuantityAfter} ({adj.Reason})",
                        userId);
                    // CreateAdjustment → MovementType = Adjustment

                    _movementRepository.Create(movement);
                }

                _adjustmentRepository.SaveChanges();
                _itemRepository.SaveChanges();
                _movementRepository.SaveChanges();
                return result.Succeeded("اصلاح موجودی تأیید شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Cancel(CancelAdjustmentCommand command)
        {
            var result = new OperationResult();
            var adj = _adjustmentRepository.Get(command.AdjustmentId);
            if (adj == null)
                return result.Failed("سند یافت نشد.");
            try
            {
                adj.Cancel(_authHelper.CurrentAccountId());
                _adjustmentRepository.SaveChanges();
                return result.Succeeded("لغو شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public List<AdjustmentDto> Search(long? storeId, StockAdjustmentStatus? status)
        {
            return (_adjustmentRepository.Search(storeId, status) ?? new())
                .Select(Map).ToList();
        }

        public AdjustmentDto GetDetails(long id)
        {
            var e = _adjustmentRepository.GetWithLines(id);
            return e == null ? null : Map(e);
        }

        private static AdjustmentDto Map(StockAdjustment x) => new()
        {
            Id = x.Id,
            Number = x.Number,
            StoreId = x.StoreId,
            Status = x.Status,
            StatusTitle = x.Status.ToString(),
            Reason = x.Reason,
            ReasonTitle = x.Reason.ToString(),
            Note = x.Note,
            ConfirmedAt = x.ConfirmedAt,
            Lines = x.Lines?.Select(l => new AdjustmentLineDto
            {
                InventoryItemId = l.InventoryItemId,
                PartId = l.PartId,
                QuantityBefore = l.QuantityBefore,
                QuantityAfter = l.QuantityAfter,
                QuantityDelta = l.QuantityDelta,
                SerialNumber = l.SerialNumber,
                BatchNumber = l.BatchNumber
            }).ToList() ?? new()
        };
    }
}
