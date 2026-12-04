using global::PartManagement.Domain.InventoryAgg.AdjustmentAgg.Enum;

namespace PartManagement.Application.Contracts.Inventory.Adjustment.DTOs
{
    public class AdjustmentDto
    {
        public long Id { get; set; }
        public string? Number { get; set; }
        public long StoreId { get; set; }
        public StockAdjustmentStatus Status { get; set; }
        public string? StatusTitle { get; set; }
        public StockAdjustmentReason Reason { get; set; }
        public string? ReasonTitle { get; set; }
        public string? Note { get; set; }
        public DateTime? ConfirmedAt { get; set; }
        public List<AdjustmentLineDto> Lines { get; set; }
    }
}
