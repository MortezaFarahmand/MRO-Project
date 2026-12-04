using PartManagement.Domain.InventoryAgg.StockCountAgg.Enum;

namespace PartManagement.Application.Contracts.Inventory.StockCount.DTOs
{
    public class StockCountLineDto
    {
        public long Id { get; set; }
        public long InventoryItemId { get; set; }
        public long PartId { get; set; }
        public string PartNumber { get; set; }
        public string SerialNumber { get; set; }
        public string BatchNumber { get; set; }
        public decimal SystemQuantity { get; set; }
        public decimal? CountedQuantity { get; set; }
        public decimal? QuantityCounted1 { get; set; }
        public decimal? QuantityCounted2 { get; set; }
        public decimal? QuantityCounted3 { get; set; }
        public decimal? Variance { get; set; }
    }

    public class StockCountDto
    {
        public long Id { get; set; }
        public string Number { get; set; }
        public long OrganizationId { get; set; }
        public long StoreId { get; set; }
        public StockCountStatus Status { get; set; }
        public string Note { get; set; }
        public long? AdjustmentId { get; set; }
        public int CurrentStage { get; set; }
        public int MaxStages { get; set; }
        public bool HasOverride { get; set; }
        public List<StockCountLineDto> Lines { get; set; } = new();
    }
}