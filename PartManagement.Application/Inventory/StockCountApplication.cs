using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.Adjustment;
using PartManagement.Application.Contracts.Inventory.Adjustment.Commands;
using PartManagement.Application.Contracts.Inventory.StockCount;
using PartManagement.Application.Contracts.Inventory.StockCount.Commands;
using PartManagement.Application.Contracts.Inventory.StockCount.DTOs;
using PartManagement.Domain.InventoryAgg.AdjustmentAgg;
using PartManagement.Domain.InventoryAgg.AdjustmentAgg.Enum;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg.Enum;
using PartManagement.Domain.InventoryAgg.StockCountAgg;
using PartManagement.Domain.InventoryAgg.StockCountAgg.Enum;

namespace PartManagement.Application.Inventory
{
    public class StockCountApplication : IStockCountApplication
    {
        private readonly IStockCountRepository _countRepository;
        private readonly IInventoryItemRepository _itemRepository;
        private readonly IStockAdjustmentApplication _adjustmentApplication;
        private readonly IStockAdjustmentRepository _adjustmentRepository;
        private readonly IAuthHelper _authHelper;
        private readonly IDocumentNumberGenerator _numberGenerator;

        public StockCountApplication(
            IStockCountRepository countRepository,
            IInventoryItemRepository itemRepository,
            IStockAdjustmentApplication adjustmentApplication,
            IStockAdjustmentRepository adjustmentRepository,
            IAuthHelper authHelper,
            IDocumentNumberGenerator numberGenerator)
        {
            _countRepository = countRepository;
            _itemRepository = itemRepository;
            _adjustmentApplication = adjustmentApplication;
            _adjustmentRepository = adjustmentRepository;
            _authHelper = authHelper;
            _numberGenerator = numberGenerator;
        }

        public OperationResult Create(CreateStockCountCommand command)
        {
            var result = new OperationResult();
            var open = _countRepository.GetOpenByStore(command.StoreId);
            if (open != null)
                return result.Failed("برای این انبار یک شمارش باز وجود دارد.");

            var orgId = _authHelper.CurrentAccountIsAdmin()
                ? (long?)null
                : _authHelper.CurrentAccountOrganizationId();

            var items = _itemRepository.SearchOnHand(
                command.StoreId, null, null, null, null,
                InventoryStatus.InStock, null, orgId, true);

            if (items == null || items.Count == 0)
                return result.Failed("موجودی قابل شمارش در این انبار نیست.");

            // فرض: حداکثر مراحل از تنظیم انبار خوانده می‌شود. اگر متد ندارید، ۱ قرار دهید.
            int maxStages = 3;
            // var store = _storeRepository.Get(command.StoreId);
            // maxStages = store?.StockCountStages ?? 1;

            var number = _numberGenerator.Next("CC", _authHelper.CurrentAccountOrganizationId());
            var count = StockCount.Create(
                number,
                _authHelper.CurrentAccountOrganizationId() ?? items[0].OwnerOrganizationId ?? 0,
                command.StoreId,
                command.Note,
                maxStages);

            foreach (var item in items)
            {
                count.AddLine(StockCountLine.Create(
                    item.Id,
                    item.PartId,
                    item.Part?.PartNumber,
                    item.SerialNumber,
                    item.BatchNumber,
                    item.Quantity ?? 0));
            }

            _countRepository.Create(count);
            _countRepository.SaveChanges();
            return result.Succeeded("شمارش انبار شروع شد. " + number);
        }

        public OperationResult Save(SaveStockCountCommand command)
        {
            var result = new OperationResult();
            var count = _countRepository.GetWithLines(command.StockCountId);
            if (count == null)
                return result.Failed("شمارش یافت نشد.");

            try
            {
                foreach (var line in command.Lines ?? new List<SaveStockCountLineInput>())
                {
                    count.SetCountedForStage(line.LineId, line.CountedQuantity, count.CurrentStage);
                }

                _countRepository.SaveChanges();
                return result.Succeeded("مقادیر شمارش ذخیره شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Confirm(ConfirmStockCountCommand command)
        {
            var result = new OperationResult();
            var count = _countRepository.GetWithLines(command.StockCountId);
            if (count == null)
                return result.Failed("شمارش یافت نشد.");

            try
            {
                if (count.CurrentStage < count.MaxStages && !count.HasOverride)
                    return result.Failed("شمارش به مرحله نهایی نرسیده است. برای تأیید زودهنگام نیاز به اورراید دارید.");

                if (count.Lines.Any(x => !x.FinalCounted.HasValue))
                    return result.Failed("همهٔ خط‌ها باید شمارش شده باشند.");

                long? adjustmentId = null;
                var deltas = count.Lines.Where(x => x.Variance.HasValue && x.Variance.Value != 0).ToList();

                if (deltas.Count > 0)
                {
                    var create = _adjustmentApplication.Create(new CreateAdjustmentCommand
                    {
                        StoreId = count.StoreId,
                        Reason = StockAdjustmentReason.CycleCount,
                        Note = "انبارگردانی " + count.Number,
                        Lines = deltas.Select(x => new AdjustmentLineInput
                        {
                            InventoryItemId = x.InventoryItemId,
                            QuantityAfter = x.FinalCounted.Value
                        }).ToList()
                    });

                    if (!create.IsSucceeded)
                        return result.Failed(create.Message);

                    var created = _adjustmentRepository.GetLatestDraft(count.StoreId);
                    if (created == null)
                        return result.Failed("سند اصلاح ساخته نشد.");

                    var confirmAdj = _adjustmentApplication.Confirm(new ConfirmAdjustmentCommand { AdjustmentId = created.Id });
                    if (!confirmAdj.IsSucceeded)
                        return result.Failed(confirmAdj.Message);

                    adjustmentId = created.Id;
                }

                count.Confirm(_authHelper.CurrentAccountId(), adjustmentId);
                _countRepository.SaveChanges();

                return result.Succeeded(adjustmentId.HasValue
                    ? "شمارش تأیید و اصلاح موجودی ثبت شد."
                    : "شمارش بدون اختلاف تأیید شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public StockCountDto GetOpen(long storeId)
        {
            return Map(_countRepository.GetOpenByStore(storeId));
        }

        public StockCountDto GetDetails(long id)
        {
            return Map(_countRepository.GetWithLines(id));
        }

        public List<StockCountDto> Search(long? storeId, StockCountStatus? status)
        {
            return (_countRepository.Search(storeId, status) ?? new List<StockCount>())
                .Select(x => Map(x, includeLines: false))
                .ToList();
        }

        public OperationResult AdvanceStage(long stockCountId)
        {
            var result = new OperationResult();
            var count = _countRepository.GetWithLines(stockCountId);
            if (count == null)
                return result.Failed("شمارش یافت نشد.");

            try
            {
                count.AdvanceStage();
                _countRepository.SaveChanges();
                return result.Succeeded($"مرحله به {count.CurrentStage} تغییر کرد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult SetOverride(long stockCountId, string note)
        {
            var result = new OperationResult();
            var count = _countRepository.GetWithLines(stockCountId);
            if (count == null)
                return result.Failed("شمارش یافت نشد.");

            if (count.Status != StockCountStatus.Draft)
                return result.Failed("فقط پیش‌نویس قابل اورراید است.");

            try
            {
                count.SetOverride(_authHelper.CurrentAccountId(), note);
                _countRepository.SaveChanges();
                return result.Succeeded("اورراید ثبت شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Cancel(long stockCountId)
        {
            var result = new OperationResult();
            var count = _countRepository.Get(stockCountId);
            if (count == null)
                return result.Failed("شمارش یافت نشد.");

            try
            {
                count.Cancel();
                _countRepository.SaveChanges();
                return result.Succeeded("شمارش لغو شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        private static StockCountDto Map(StockCount count, bool includeLines = true)
        {
            if (count == null)
                return null;

            return new StockCountDto
            {
                Id = count.Id,
                Number = count.Number,
                OrganizationId = count.OrganizationId,
                StoreId = count.StoreId,
                Status = count.Status,
                Note = count.Note,
                AdjustmentId = count.AdjustmentId,
                CurrentStage = count.CurrentStage,
                MaxStages = count.MaxStages,
                HasOverride = count.HasOverride,
                Lines = includeLines
                    ? count.Lines.Select(x => new StockCountLineDto
                    {
                        Id = x.Id,
                        InventoryItemId = x.InventoryItemId,
                        PartId = x.PartId,
                        PartNumber = x.PartNumber,
                        SerialNumber = x.SerialNumber,
                        BatchNumber = x.BatchNumber,
                        SystemQuantity = x.QuantityBook,
                        CountedQuantity = x.FinalCounted,
                        QuantityCounted1 = x.QuantityCounted1,
                        QuantityCounted2 = x.QuantityCounted2,
                        QuantityCounted3 = x.QuantityCounted3,
                        Variance = x.Variance
                    }).ToList()
                    : new List<StockCountLineDto>()
            };
        }
    }
}