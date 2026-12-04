using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.StockLevel;
using PartManagement.Application.Contracts.Inventory.StockLevel.Commands;
using PartManagement.Application.Contracts.Inventory.StockLevel.DTOs;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.InventoryAgg.StockLevelAgg;
using PartManagement.Domain.PartAgg;
using PartManagement.Domain.Stock.StoreAgg;
using PartManagement.Domain.StockAgg.StoreAgg;

namespace PartManagement.Application.Inventory
{
    public class PartStoreStockLevelApplication : IPartStoreStockLevelApplication
    {
        private readonly IPartStoreStockLevelRepository _levelRepository;
        private readonly IInventoryItemRepository _itemRepository;
        private readonly IPartRepository _partRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly IAuthHelper _authHelper;
        private readonly IOrganizationCapabilityChecker _capabilityChecker;

        public PartStoreStockLevelApplication(
            IPartStoreStockLevelRepository levelRepository,
            IInventoryItemRepository itemRepository,
            IPartRepository partRepository,
            IStoreRepository storeRepository,
            IAuthHelper authHelper,
            IOrganizationCapabilityChecker capabilityChecker)
        {
            _levelRepository = levelRepository;
            _itemRepository = itemRepository;
            _partRepository = partRepository;
            _storeRepository = storeRepository;
            _authHelper = authHelper;
            _capabilityChecker = capabilityChecker;
        }

        public OperationResult Create(CreatePartStoreStockLevelCommand command)
        {
            var result = new OperationResult();
            if (!_capabilityChecker.CurrentHas(OrganizationCapability.Stores))
                return result.Failed("قابلیت انبار برای این سازمان فعال نیست.");

            var store = _storeRepository.Get(command.StoreId);
            if (store == null)
                return result.Failed("انبار یافت نشد.");

            var orgId = CurrentOrganizationId() ?? store.OrganizationId;
            if (orgId == null)
                return result.Failed("سازمان انبار مشخص نیست.");

            if (_partRepository.Get(command.PartId) == null)
                return result.Failed("قطعه یافت نشد.");

            var existing = _levelRepository.GetByPartAndStore(command.PartId, command.StoreId);
            if (existing != null)
                return result.Failed("برای این قطعه در این انبار سطح موجودی ثبت شده است.");

            try
            {
                var level = PartStoreStockLevel.Create(
                    orgId.Value,
                    command.PartId,
                    command.StoreId,
                    command.MinQuantity,
                    command.MaxQuantity,
                    command.ReorderQuantity,
                    _authHelper.CurrentAccountId());

                _levelRepository.Create(level);
                _levelRepository.SaveChanges();
                return result.Succeeded("سطح موجودی ثبت شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Edit(EditPartStoreStockLevelCommand command)
        {
            var result = new OperationResult();
            var level = _levelRepository.Get(command.Id);
            if (level == null)
                return result.Failed("سطح موجودی یافت نشد.");

            if (!CanAccess(level.OrganizationId))
                return result.Failed("دسترسی غیرمجاز.");

            try
            {
                level.Edit(
                    command.MinQuantity,
                    command.MaxQuantity,
                    command.ReorderQuantity,
                    _authHelper.CurrentAccountId());
                _levelRepository.SaveChanges();
                return result.Succeeded("سطح موجودی ویرایش شد.");
            }
            catch (Exception ex)
            {
                return result.Failed(ex.Message);
            }
        }

        public OperationResult Remove(RemovePartStoreStockLevelCommand command)
        {
            var result = new OperationResult();
            var level = _levelRepository.Get(command.Id);
            if (level == null)
                return result.Failed("سطح موجودی یافت نشد.");

            if (!CanAccess(level.OrganizationId))
                return result.Failed("دسترسی غیرمجاز.");

            level.Deactivate(_authHelper.CurrentAccountId());
            _levelRepository.SaveChanges();
            return result.Succeeded("سطح موجودی غیرفعال شد.");
        }

        public List<PartStoreStockLevelDto> Search(long? storeId, long? partId, bool? isActive)
        {
            var orgId = _authHelper.CurrentAccountIsAdmin()
                ? (long?)null
                : _authHelper.CurrentAccountOrganizationId();

            var levels = _levelRepository.Search(storeId, partId, orgId, isActive) ?? new List<PartStoreStockLevel>();
            return levels.Select(Map).ToList();
        }

        private PartStoreStockLevelDto Map(PartStoreStockLevel level)
        {
            var part = _partRepository.Get(level.PartId);
            var store = _storeRepository.Get(level.StoreId);
            return new PartStoreStockLevelDto
            {
                Id = level.Id,
                OrganizationId = level.OrganizationId,
                PartId = level.PartId,
                PartNumber = part?.PartNumber,
                StoreId = level.StoreId,
                StoreName = store == null ? level.StoreId.ToString() : store.Name,
                MinQuantity = level.MinQuantity,
                MaxQuantity = level.MaxQuantity,
                ReorderQuantity = level.ReorderQuantity,
                OnHandQuantity = _itemRepository.GetOnHandQuantity(level.PartId, level.StoreId),
                IsActive = level.IsActive
            };
        }

        private long? CurrentOrganizationId()
        {
            return _authHelper.CurrentAccountOrganizationId();
        }

        private bool CanAccess(long organizationId)
        {
            if (_authHelper.CurrentAccountIsAdmin())
                return true;
            return _authHelper.CurrentAccountOrganizationId() == organizationId;
        }
    }
}
