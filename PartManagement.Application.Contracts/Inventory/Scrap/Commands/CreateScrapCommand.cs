using PartManagement.Domain.InventoryAgg.ScrapAgg.Enums;

namespace PartManagement.Application.Contracts.Inventory.Scrap.Commands
{
    public class CreateScrapCommand
    {
        public long StoreId { get; set; }
        public StockScrapReason Reason { get; set; }
        public string? Note { get; set; }
        public List<ScrapLineInput> Lines { get; set; } = new List<ScrapLineInput>();
    }
}