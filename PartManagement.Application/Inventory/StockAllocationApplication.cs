using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.Allocation;
using PartManagement.Application.Contracts.Inventory.Allocation.Commands;
using PartManagement.Application.Contracts.Inventory.Allocation.DTOs;
using PartManagement.Domain.InventoryAgg.AllocationAgg;
using PartManagement.Domain.InventoryAgg.AllocationAgg.Enums;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg.Enum;

namespace PartManagement.Application.Inventory
{
    public class StockAllocationApplication : IStockAllocationApplication
    {
        private readonly IStockAllocationRepository _allocationRepository;
        private readonly IInventoryItemRepository _itemRepository;
        private readonly IAuthHelper _authHelper;
        private readonly IDocumentNumberGenerator _documentNumberGenerator;


        public StockAllocationApplication(
            IStockAllocationRepository allocationRepository,
            IInventoryItemRepository itemRepository,
            IAuthHelper authHelper,
            IDocumentNumberGenerator documentNumberGenerator)
        {
            _allocationRepository = allocationRepository;
            _itemRepository = itemRepository;
            _authHelper = authHelper;
            _documentNumberGenerator = documentNumberGenerator;
        }

        public OperationResult Create(CreateAllocationCommand command)
        {
            var result = new OperationResult();

            if (command == null)
                return result.Failed("دستور نامعتبر است.");
            if (command.StoreId <= 0)
                return result.Failed("انبار الزامی است.");
            if (command.Lines == null || command.Lines.Count == 0)
                return result.Failed("حداقل یک خط رزرو لازم است.");

            try
            {
                var organizationId = _authHelper.CurrentAccountOrganizationId() ?? 0;
                var number = _documentNumberGenerator.Next("AL", _authHelper.CurrentAccountOrganizationId());

                var allocation = StockAllocation.Create(
                    number,
                    organizationId,
                    command.StoreId,
                    command.WorkOrderId,
                    command.AircraftId,
                    command.Note ?? string.Empty);

                foreach (var line in command.Lines)
                {
                    var item = _itemRepository.Get(line.InventoryItemId);
                    if (item == null)
                        return result.Failed($"موجودی {line.InventoryItemId} یافت نشد.");

                    if (item.StoreId != command.StoreId)
                        return result.Failed($"قلم {item.Id} متعلق به انبار انتخاب‌شده نیست.");

                    if (item.Status != InventoryStatus.InStock)
                        return result.Failed($"قلم {item.Id} در وضعیت InStock نیست.");

                    if (item.NeedsPutaway)
                        return result.Failed($"قلم {item.Id} منتظر Putaway است.");

                    var qty = line.Quantity;
                    if (qty <= 0)
                        qty = 1;

                    if (!string.IsNullOrWhiteSpace(item.SerialNumber))
                        qty = 1;

                    allocation.AddLine(StockAllocationLine.Create(
                        item.Id,
                        item.PartId,
                        qty,
                        item.SerialNumber ?? string.Empty,
                        item.BatchNumber ?? string.Empty));
                }

                _allocationRepository.Create(allocation);
                _allocationRepository.SaveChanges();
                return result.Succeeded("پیش‌نویس رزرو ثبت شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Confirm(ConfirmAllocationCommand command)
        {
            var result = new OperationResult();

            if (command == null || command.AllocationId <= 0)
                return result.Failed("شناسه سند نامعتبر است.");

            var allocation = _allocationRepository.GetWithLines(command.AllocationId);
            if (allocation == null)
                return result.Failed("سند رزرو یافت نشد.");

            try
            {
                var userId = _authHelper.CurrentAccountId();
                allocation.Confirm(userId);

                foreach (var line in allocation.Lines)
                {
                    var item = _itemRepository.Get(line.InventoryItemId);
                    if (item == null)
                        return result.Failed($"موجودی {line.InventoryItemId} یافت نشد.");

                    item.Allocate(line.Quantity);

                    if (allocation.AircraftId.HasValue)
                        item.SetAircraft(allocation.AircraftId);
                }

                _allocationRepository.SaveChanges();
                _itemRepository.SaveChanges();
                return result.Succeeded("رزرو فعال شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Release(ReleaseAllocationCommand command)
        {
            var result = new OperationResult();

            if (command == null || command.AllocationId <= 0)
                return result.Failed("شناسه سند نامعتبر است.");

            var allocation = _allocationRepository.GetWithLines(command.AllocationId);
            if (allocation == null)
                return result.Failed("سند رزرو یافت نشد.");

            try
            {
                var userId = _authHelper.CurrentAccountId();
                allocation.Release(userId);

                foreach (var line in allocation.Lines)
                {
                    var item = _itemRepository.Get(line.InventoryItemId);
                    if (item == null)
                        continue;

                    if (item.Status == InventoryStatus.Allocated)
                    {
                        item.ReleaseAllocation();
                        item.SetAircraft(null);
                    }
                }

                _allocationRepository.SaveChanges();
                _itemRepository.SaveChanges();
                return result.Succeeded("رزرو آزاد شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Cancel(CancelAllocationCommand command)
        {
            var result = new OperationResult();

            if (command == null || command.AllocationId <= 0)
                return result.Failed("شناسه سند نامعتبر است.");

            var allocation = _allocationRepository.GetWithLines(command.AllocationId);
            if (allocation == null)
                return result.Failed("سند رزرو یافت نشد.");

            try
            {
                if (allocation.Status == StockAllocationStatus.Active)
                {
                    foreach (var line in allocation.Lines)
                    {
                        var item = _itemRepository.Get(line.InventoryItemId);
                        if (item != null && item.Status == InventoryStatus.Allocated)
                        {
                            item.ReleaseAllocation();
                            item.SetAircraft(null);
                        }
                    }
                }

                allocation.Cancel(_authHelper.CurrentAccountId());
                _allocationRepository.SaveChanges();
                _itemRepository.SaveChanges();
                return result.Succeeded("سند رزرو لغو شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public List<AllocationDto> Search(long? storeId, long? workOrderId, StockAllocationStatus? status)
        {
            var list = _allocationRepository.Search(storeId, workOrderId, status)
                       ?? new List<StockAllocation>();
            return list.Select(Map).ToList();
        }

        public AllocationDto GetDetails(long id)
        {
            var entity = _allocationRepository.GetWithLines(id);
            if (entity == null)
                return null;
            return Map(entity);
        }

        private static AllocationDto Map(StockAllocation entity)
        {
            return new AllocationDto
            {
                Id = entity.Id,
                Number = entity.Number,
                StoreId = entity.StoreId,
                WorkOrderId = entity.WorkOrderId,
                AircraftId = entity.AircraftId,
                Status = entity.Status,
                StatusTitle = entity.Status.ToString(),
                Note = entity.Note,
                ConfirmedAt = entity.ConfirmedAt,
                ReleasedAt = entity.ReleasedAt,
                Lines = entity.Lines == null
                    ? new List<AllocationLineDto>()
                    : entity.Lines.Select(l => new AllocationLineDto
                    {
                        InventoryItemId = l.InventoryItemId,
                        PartId = l.PartId,
                        Quantity = l.Quantity,
                        SerialNumber = l.SerialNumber,
                        BatchNumber = l.BatchNumber
                    }).ToList()
            };
        }
    }
}