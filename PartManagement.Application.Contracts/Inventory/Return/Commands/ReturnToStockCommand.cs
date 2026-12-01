namespace PartManagement.Application.Contracts.Inventory.Return.Commands
{
    public class ReturnToStockCommand
    {
        public long InventoryItemId { get; set; }
        public decimal Quantity { get; set; } = 1;
        public long? StoreId { get; set; }
        public string SourceType { get; set; } = "Manual"; // AircraftReturn | ShopReturn | Unused | Manual
        public string Note { get; set; }
        public bool RequirePutaway { get; set; } = true; // پیش‌فرض: true برای سریال برگشتی
    }
}
