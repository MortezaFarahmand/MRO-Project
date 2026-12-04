namespace PartManagement.Application.Contracts.Inventory.Adjustment.DTOs
{
    public class AdjustmentLineDto
    {
        public long InventoryItemId { get; set; }
        public long PartId { get; set; }
        public decimal QuantityBefore { get; set; }
        public decimal QuantityAfter { get; set; }
        public decimal QuantityDelta { get; set; }
        public string? SerialNumber { get; set; }
        public string? BatchNumber { get; set; }
    }
}
