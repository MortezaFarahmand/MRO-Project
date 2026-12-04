using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.StockLevel.Queries;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.InventoryAgg.StockLevelAgg;
using PartManagement.Domain.PartAgg;
using PartManagement.Domain.Stock.StoreAgg;
using PartManagement.Domain.StockAgg.StoreAgg;

namespace PartManagement.Application.Inventory
{
    public class StockLevelQuery : IStockLevelQuery
    {
        private readonly IPartStoreStockLevelRepository _levelRepository;
        private readonly IInventoryItemRepository _itemRepository;
        private readonly IPartRepository _partRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly IAuthHelper _authHelper;

        public StockLevelQuery(
            IPartStoreStockLevelRepository levelRepository,
            IInventoryItemRepository itemRepository,
            IPartRepository partRepository,
            IStoreRepository storeRepository,
            IAuthHelper authHelper)
        {
            _levelRepository = levelRepository;
            _itemRepository = itemRepository;
            _partRepository = partRepository;
            _storeRepository = storeRepository;
            _authHelper = authHelper;
        }

        public List<StockAlertDto> GetAlerts(StockAlertQueryModel query)
        {
            query ??= new StockAlertQueryModel();
            var alerts = new List<StockAlertDto>();
            var orgId = _authHelper.CurrentAccountIsAdmin()
                ? (long?)null
                : _authHelper.CurrentAccountOrganizationId();

            if (query.IncludeLowStock)
                alerts.AddRange(LowStock(query.StoreId, orgId));

            if (query.IncludeExpiry)
                alerts.AddRange(Expiry(query, orgId));

            return alerts;
        }

        private IEnumerable<StockAlertDto> LowStock(long? storeId, long? orgId)
        {
            var levels = _levelRepository.Search(storeId, null, orgId, true) ?? new List<PartStoreStockLevel>();
            foreach (var level in levels)
            {
                var onHand = _itemRepository.GetOnHandQuantity(level.PartId, level.StoreId);
                if (onHand >= level.MinQuantity)
                    continue;

                var part = _partRepository.Get(level.PartId);
                yield return new StockAlertDto
                {
                    AlertType = "LowStock",
                    PartId = level.PartId,
                    PartNumber = part?.PartNumber,
                    StoreId = level.StoreId,
                    StoreName = StoreName(level.StoreId),
                    Quantity = onHand,
                    MinQuantity = level.MinQuantity,
                    Message = "موجودی از حداقل تعریف‌شده کمتر است."
                };
            }
        }

        private IEnumerable<StockAlertDto> Expiry(StockAlertQueryModel query, long? orgId)
        {
            var days = query.ExpiryWithinDays <= 0 ? 30 : query.ExpiryWithinDays;
            var until = DateTime.UtcNow.Date.AddDays(days);
            var items = _itemRepository.GetExpiring(query.StoreId, orgId, until) ?? new List<InventoryItem>();

            foreach (var item in items)
            {
                var daysLeft = item.ExpireDate.HasValue
                    ? (int)(item.ExpireDate.Value.Date - DateTime.UtcNow.Date).TotalDays
                    : (int?)null;
                var expired = daysLeft.HasValue && daysLeft.Value < 0;

                yield return new StockAlertDto
                {
                    AlertType = expired ? "Expired" : "Expiry",
                    PartId = item.PartId,
                    PartNumber = item.Part?.PartNumber,
                    InventoryItemId = item.Id,
                    StoreId = item.StoreId ?? 0,
                    StoreName = item.StoreId.HasValue ? StoreName(item.StoreId.Value) : "",
                    SerialNumber = item.SerialNumber,
                    BatchNumber = item.BatchNumber,
                    Quantity = item.Quantity,
                    ExpireDate = item.ExpireDate,
                    DaysToExpire = daysLeft,
                    Message = expired ? "تاریخ انقضا گذشته است." : "تاریخ انقضا نزدیک است."
                };
            }
        }

        private string StoreName(long storeId)
        {
            var store = _storeRepository.Get(storeId);
            return store == null ? storeId.ToString() : store.Name;
        }
    }
}
