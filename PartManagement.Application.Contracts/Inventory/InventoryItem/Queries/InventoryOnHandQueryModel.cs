using PartManagement.Domain.InventoryAgg.InventoryItemAgg.Enum;

namespace PartManagement.Application.Contracts.Inventory.InventoryItem.Queries
{
    public class InventoryOnHandQueryModel
    {
        public long? StoreId { get; set; }
        public long? PartId { get; set; }
        public string? PartNumber { get; set; }
        public string? SerialNumber { get; set; }
        public string? BatchNumber { get; set; }
        public InventoryStatus? Status { get; set; }
        public bool? NeedsPutaway { get; set; }
        public long? OrganizationId { get; set; }
        public bool OnlyPositiveQuantity { get; set; } = true;
    }
}