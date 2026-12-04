using PartManagement.Application.Contracts.Inventory.StockMovement.Queries;
using PartManagement.Domain.InventoryAgg.StockMovementAgg;

namespace PartManagement.Application.Inventory
{
    public class StockMovementQuery : IStockMovementQuery
    {
        private readonly IStockMovementRepository _movementRepository;

        public StockMovementQuery(IStockMovementRepository movementRepository)
        {
            _movementRepository = movementRepository;
        }

        public List<StockMovementHistoryDto> GetMovementsByItem(long inventoryItemId)
        {
            var list = _movementRepository.GetByInventoryItemId(inventoryItemId)
                       ?? new List<StockMovement>();
            return list.Select(Map).ToList();
        }

        public List<StockMovementHistoryDto> GetMovementsByStore(long storeId, int take = 100)
        {
            var list = _movementRepository.GetByStoreId(storeId, take)
                       ?? new List<StockMovement>();
            return list.Select(Map).ToList();
        }

        public List<StockMovementHistoryDto> Search(StockMovementHistoryQueryModel query)
        {
            if (query == null)
                return new List<StockMovementHistoryDto>();

            if (query.InventoryItemId.HasValue && query.InventoryItemId.Value > 0)
                return GetMovementsByItem(query.InventoryItemId.Value);

            if (query.StoreId.HasValue && query.StoreId.Value > 0)
                return GetMovementsByStore(query.StoreId.Value, query.Take > 0 ? query.Take : 100);

            return new List<StockMovementHistoryDto>();
        }

        private static StockMovementHistoryDto Map(StockMovement m)
        {
            return new StockMovementHistoryDto
            {
                Id = m.Id,
                MovementNumber = m.MovementNumber,
                MovementType = m.MovementType.ToString(),
                PartId = m.PartId,
                StoreId = m.ToStoreId ?? m.FromStoreId,
                Quantity = m.Quantity,
                SerialNumber = m.SerialNumber,
                BatchNumber = m.BatchNumber,
                InventoryItemId = m.InventoryItemId,
                RelatedDocumentId = m.RelatedDocumentId,
                RelatedDocumentType = m.RelatedDocumentType,
                Note = m.Note,
                CreatedBy = m.CreatedBy,
                CreationDate = m.CreationDate
            };
        }
    }
}