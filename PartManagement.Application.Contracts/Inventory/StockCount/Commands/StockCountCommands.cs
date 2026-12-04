namespace PartManagement.Application.Contracts.Inventory.StockCount.Commands
{
    public class CreateStockCountCommand
    {
        public long StoreId { get; set; }
        public string Note { get; set; }
    }

    public class SaveStockCountLineInput
    {
        public long LineId { get; set; }
        public decimal CountedQuantity { get; set; }
    }

    public class SaveStockCountCommand
    {
        public long StockCountId { get; set; }
        public List<SaveStockCountLineInput> Lines { get; set; } = new();
    }

    public class ConfirmStockCountCommand
    {
        public long StockCountId { get; set; }
    }
}
