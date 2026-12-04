using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.InventoryItem.Queries;
using PartManagement.Application.Contracts.Inventory.StockMovement.Queries;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.Stock.StoreAgg;

namespace PartManagement.Application.Inventory
{
    public class InventoryItemQuery : IInventoryItemQuery
    {
        private readonly IInventoryItemRepository _itemRepository;
        private readonly IStockMovementQuery _movementQuery;
        private readonly IStoreRepository _storeRepository;
        private readonly IAuthHelper _authHelper;

        public InventoryItemQuery(
            IInventoryItemRepository itemRepository,
            IStockMovementQuery movementQuery,
            IStoreRepository storeRepository,
            IAuthHelper authHelper)
        {
            _itemRepository = itemRepository;
            _movementQuery = movementQuery;
            _storeRepository = storeRepository;
            _authHelper = authHelper;
        }

        public List<InventoryOnHandDto> SearchOnHand(InventoryOnHandQueryModel query)
        {
            if (query == null)
                query = new InventoryOnHandQueryModel();

            long? organizationId = query.OrganizationId;
            if (!_authHelper.CurrentAccountIsAdmin())
                organizationId = _authHelper.CurrentAccountOrganizationId();

            var items = _itemRepository.SearchOnHand(
                query.StoreId,
                query.PartId,
                query.PartNumber,
                query.SerialNumber,
                query.BatchNumber,
                query.Status,
                query.NeedsPutaway,
                organizationId,
                query.OnlyPositiveQuantity) ?? new List<InventoryItem>();

            var storeNameCache = new Dictionary<long, string>();

            return items.Select(item => MapOnHand(item, storeNameCache)).ToList();
        }

        public InventoryOnHandDto GetOnHandItem(long inventoryItemId)
        {
            var item = _itemRepository.Get(inventoryItemId);
            if (item == null)
                return null;

            var withPart = _itemRepository.SearchOnHand(
                item.StoreId,
                item.PartId,
                null,
                null,
                null,
                null,
                null,
                item.OwnerOrganizationId,
                onlyPositiveQuantity: false);

            var match = withPart != null
                ? withPart.FirstOrDefault(x => x.Id == inventoryItemId)
                : null;

            var source = match ?? item;
            var cache = new Dictionary<long, string>();
            return MapOnHand(source, cache);
        }

        private InventoryOnHandDto MapOnHand(
            InventoryItem item,
            Dictionary<long, string> storeNameCache)
        {
            string storeName = null;
            if (item.StoreId.HasValue)
            {
                if (!storeNameCache.TryGetValue(item.StoreId.Value, out storeName))
                {
                    var store = _storeRepository.Get(item.StoreId.Value);
                    storeName = store != null ? store.Name : null;
                    storeNameCache[item.StoreId.Value] = storeName;
                }
            }

            return new InventoryOnHandDto
            {
                InventoryItemId = item.Id,
                PartId = item.PartId,
                PartNumber = item.Part != null ? item.Part.PartNumber : null,
                SerialNumber = item.SerialNumber,
                BatchNumber = item.BatchNumber,
                Quantity = item.Quantity ?? 0,
                StoreId = item.StoreId,
                StoreName = storeName,
                ZoneId = item.ZoneId ?? item.CurrentZoneId,
                Status = item.Status.ToString(),
                NeedsPutaway = item.NeedsPutaway,
                AircraftId = item.AircraftId,
                OwnerOrganizationId = item.OwnerOrganizationId,
                ExpireDate = item.ExpireDate,
                ManufactureDate = item.ManufactureDate
            };
        }

        public InventoryItemProfileDto GetProfile(long inventoryItemId)
        {
            var item = _itemRepository.GetWithPart(inventoryItemId);
            if (item == null)
                return null;

            if (!_authHelper.CurrentAccountIsAdmin())
            {
                var orgId = _authHelper.CurrentAccountOrganizationId();
                if (orgId.HasValue
                    && item.OwnerOrganizationId.HasValue
                    && item.OwnerOrganizationId.Value != orgId.Value)
                {
                    return null;
                }
            }

            return BuildProfile(item);
        }

        public InventoryItemProfileDto FindProfile(InventoryItemProfileQueryModel query)
        {
            if (query == null)
                return null;

            if (query.InventoryItemId.HasValue && query.InventoryItemId.Value > 0)
                return GetProfile(query.InventoryItemId.Value);

            long? orgId = null;
            if (!_authHelper.CurrentAccountIsAdmin())
                orgId = _authHelper.CurrentAccountOrganizationId();

            InventoryItem item = null;

            if (!string.IsNullOrWhiteSpace(query.SerialNumber)
                && string.IsNullOrWhiteSpace(query.PartNumber))
            {
                item = _itemRepository.FindBySerial(query.SerialNumber.Trim(), orgId);
            }
            else if (!string.IsNullOrWhiteSpace(query.SerialNumber)
                     || !string.IsNullOrWhiteSpace(query.PartNumber))
            {
                var list = _itemRepository.FindByPartNumberAndSerial(
                    string.IsNullOrWhiteSpace(query.PartNumber) ? null : query.PartNumber.Trim(),
                    string.IsNullOrWhiteSpace(query.SerialNumber) ? null : query.SerialNumber.Trim(),
                    orgId);

                item = list != null && list.Count > 0 ? list[0] : null;
            }

            if (item == null)
                return null;

            return BuildProfile(item);
        }

        private InventoryItemProfileDto BuildProfile(InventoryItem item)
        {
            string storeName = null;
            if (item.StoreId.HasValue)
            {
                var store = _storeRepository.Get(item.StoreId.Value);
                storeName = store != null ? store.Name : null;
            }

            var movements = _movementQuery.GetMovementsByItem(item.Id)
                            ?? new List<StockMovementHistoryDto>();

            return new InventoryItemProfileDto
            {
                InventoryItemId = item.Id,
                PartId = item.PartId,
                PartNumber = item.Part != null ? item.Part.PartNumber : null,
                PartDescription = item.Part != null ? item.Part.Description : null,
                SerialNumber = item.SerialNumber,
                BatchNumber = item.BatchNumber,
                LotNumber = item.LotNumber,
                Quantity = item.Quantity ?? 0,
                Status = item.Status.ToString(),
                NeedsPutaway = item.NeedsPutaway,
                StoreId = item.StoreId,
                StoreName = storeName,
                ZoneId = item.ZoneId ?? item.CurrentZoneId,
                AircraftId = item.AircraftId,
                OwnerOrganizationId = item.OwnerOrganizationId,
                ManufactureDate = item.ManufactureDate,
                ExpireDate = item.ExpireDate,
                InstallDate = item.InstallDate,
                Note = item.Note,
                Movements = movements
            };
        }
    }
}