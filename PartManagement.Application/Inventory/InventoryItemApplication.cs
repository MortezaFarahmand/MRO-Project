using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.InventoryItem;
using PartManagement.Application.Contracts.Inventory.InventoryItem.Commands;
using PartManagement.Application.Contracts.Inventory.InventoryItem.DTOs;
using PartManagement.Application.Contracts.Inventory.InventoryItem.Queries;
using PartManagement.Application.Contracts.Inventory.Return.Commands;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.Stock.StoreAgg;

namespace PartManagement.Application.Inventory
{
    public class InventoryItemApplication : IInventoryItemApplication
    {
        private readonly IInventoryItemRepository _itemRepository;
        private readonly IAuthHelper _authHelper;
        private readonly IStoreRepository _storeRepository;

        public InventoryItemApplication(
            IInventoryItemRepository repository,
            IAuthHelper authHelper)
        {
            _itemRepository = repository;
            _authHelper = authHelper;
        }

        public OperationResult CreateSerialized(CreateSerializedInventoryCommand command)
        {
            if (_itemRepository.ExistsSerialNumber(command.SerialNumber))
                return new OperationResult().Failed("شماره سریال تکراری است");
            
            var item = InventoryItem.CreateSerialized(
                command.PartId,
                command.SerialNumber,
                command.StoreId,
                command.OwnerOrganizationId,
                command.ManufactureDate,
                command.ExpireDate,
                _authHelper.CurrentAccountId());

            _itemRepository.Create(item);
            _itemRepository.SaveChanges();

            return new OperationResult().Succeeded("قطعه سریالی با موفقیت ثبت شد");
        }

        public OperationResult CreateBatch(CreateBatchInventoryCommand command)
        {
            var item = InventoryItem.CreateBatch(
                command.PartId,
                command.BatchNumber,
                command.Quantity,
                command.StoreId,
                command.OwnerOrganizationId,
                command.ManufactureDate,
                command.ExpireDate,
                _authHelper.CurrentAccountId());

            _itemRepository.Create(item);
            _itemRepository.SaveChanges();

            return new OperationResult().Succeeded("موجودی Batch با موفقیت ثبت شد");
        }

        public OperationResult Allocate(long id)
        {
            var item = _itemRepository.Get(id);
            if (item == null)
                return new OperationResult().Failed("آیتم موجودی یافت نشد");

            item.Allocate();
            _itemRepository.SaveChanges();

            return new OperationResult().Succeeded("آیتم رزرو شد");
        }

        public OperationResult Install(InstallInventoryCommand command)
        {
            var item = _itemRepository.Get(command.Id);
            if (item == null)
                return new OperationResult().Failed("آیتم موجودی یافت نشد");

            item.Install(command.AircraftId, command.FlightHours, command.Cycles);
            _itemRepository.SaveChanges();

            return new OperationResult().Succeeded("قطعه روی هواپیما نصب شد");
        }

        public OperationResult ReturnToStock(ReturnToStockCommand command)
        {
            var item = _itemRepository.Get(command.InventoryItemId);
            if (item == null)
                return new OperationResult().Failed("آیتم موجودی یافت نشد");

            item.ReturnToStock(command.Quantity, command.StoreId);
            _itemRepository.SaveChanges();

            return new OperationResult().Succeeded("قطعه به انبار برگشت");
        }

        public OperationResult SendForRepair(long id)
        {
            var item = _itemRepository.Get(id);
            if (item == null)
                return new OperationResult().Failed("آیتم موجودی یافت نشد");

            item.SendForRepair();
            _itemRepository.SaveChanges();

            return new OperationResult().Succeeded("قطعه برای تعمیر ارسال شد");
        }

        public OperationResult Quarantine(QuarantineInventoryCommand command)
        {
            var item = _itemRepository.Get(command.Id);
            if (item == null)
                return new OperationResult().Failed("آیتم موجودی یافت نشد");

            item.Quarantine(command.Reason);
            _itemRepository.SaveChanges();

            return new OperationResult().Succeeded("آیتم به قرنطینه منتقل شد");
        }

        public OperationResult Scrap(ScrapInventoryCommand command)
        {
            var item = _itemRepository.Get(command.Id);
            if (item == null)
                return new OperationResult().Failed("آیتم موجودی یافت نشد");

            item.Scrap(command.Reason);
            _itemRepository.SaveChanges();

            return new OperationResult().Succeeded("آیتم اسقاط شد");
        }

        public InventoryItemDto GetById(long id)
        {
            var item = _itemRepository.Get(id);
            return item == null ? null : MapToDto(item);
        }

        public InventoryItemDto GetBySerialNumber(string serialNumber)
        {
            var item = _itemRepository.GetBySerialNumber(serialNumber);
            return item == null ? null : MapToDto(item);
        }

        public List<InventoryItemDto> Search(SearchInventoryQuery query)
        {
            query ??= new SearchInventoryQuery();

            var list = _itemRepository.Search(
                query.PartId,
                query.StoreId,
                query.SerialNumber,
                query.BatchNumber,
                query.Status);

            return list.Select(MapToDto).ToList();
        }

        private InventoryItemDto MapToDto(InventoryItem item)
        {
            if (item == null)
                return null;

            return new InventoryItemDto
            {
                Id = item.Id,
                PartId = item.PartId,
                PartNumber = item.Part?.PartNumber,
                StoreId = item.StoreId,
                AircraftId = item.AircraftId,
                SerialNumber = item.SerialNumber,
                BatchNumber = item.BatchNumber,
                LotNumber = item.LotNumber,
                Quantity = item.Quantity,
                Status = item.Status.ToString(),
                ZoneId = item.ZoneId,
                CurrentZoneId = item.CurrentZoneId,
                NeedsPutaway = item.NeedsPutaway,
                ManufactureDate = item.ManufactureDate,
                ExpireDate = item.ExpireDate,
                InstallDate = item.InstallDate,
                Note = item.Note ?? string.Empty,
                OwnerOrganizationId = item.OwnerOrganizationId
            };
        }

        
    }
}

