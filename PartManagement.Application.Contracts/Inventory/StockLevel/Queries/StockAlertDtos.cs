namespace PartManagement.Application.Contracts.Inventory.StockLevel.Queries
{
    public class StockAlertQueryModel
    {
        public long? StoreId { get; set; }
        public int ExpiryWithinDays { get; set; } = 30;
        public bool IncludeLowStock { get; set; } = true;
        public bool IncludeExpiry { get; set; } = true;
    }

    public class StockAlertDto
    {
        public string AlertType { get; set; }
        public long PartId { get; set; }
        public string PartNumber { get; set; }
        public long? InventoryItemId { get; set; }
        public long StoreId { get; set; }
        public string StoreName { get; set; }
        public string SerialNumber { get; set; }
        public string BatchNumber { get; set; }
        public decimal? Quantity { get; set; }
        public decimal? MinQuantity { get; set; }
        public DateTime? ExpireDate { get; set; }
        public int? DaysToExpire { get; set; }
        public string Message { get; set; }
    }
}
