using PartManagement.Domain.InventoryAgg.AdjustmentAgg.Enum;

namespace PartManagement.Application.Contracts.Inventory.Adjustment.Commands
{
    public class CreateAdjustmentCommand
    {
        public long StoreId { get; set; }
        public StockAdjustmentReason Reason { get; set; }
        public string Note { get; set; }
        public List<AdjustmentLineInput> Lines { get; set; } = new();
    }    
}
