namespace PartManagement.Application.Contracts.Inventory.StockMovement.Queries
{
    public class StockMovementHistoryDto
    {
        public long Id { get; set; }
        public string? MovementNumber { get; set; }
        public string? MovementType { get; set; }
        public long PartId { get; set; }
        public long? StoreId { get; set; }
        public decimal Quantity { get; set; }
        public string? SerialNumber { get; set; }
        public string? BatchNumber { get; set; }
        public long? InventoryItemId { get; set; }
        public long? RelatedDocumentId { get; set; }
        public string? RelatedDocumentType { get; set; }
        public string? Note { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreationDate { get; set; }
    }
}