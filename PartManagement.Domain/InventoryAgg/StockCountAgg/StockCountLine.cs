using _0_Framework.Domain;

namespace PartManagement.Domain.InventoryAgg.StockCountAgg
{
    public class StockCountLine : EntityBase
    {
        public long StockCountId { get; private set; }
        public long InventoryItemId { get; private set; }
        public long PartId { get; private set; }
        public string PartNumber { get; private set; }
        public decimal QuantityBook { get; private set; }
        public decimal? QuantityCounted1 { get; private set; }
        public decimal? QuantityCounted2 { get; private set; }
        public decimal? QuantityCounted3 { get; private set; }
        public decimal? FinalCounted { get; private set; }
        public string SerialNumber { get; private set; }
        public string BatchNumber { get; private set; }

        protected StockCountLine() { }

        public static StockCountLine Create(
            long inventoryItemId,
            long partId,
            string partNumber,
            string serialNumber,
            string batchNumber,
            decimal quantityBook)
        {
            return new StockCountLine
            {
                InventoryItemId = inventoryItemId,
                PartId = partId,
                PartNumber = partNumber ?? string.Empty,
                QuantityBook = quantityBook,
                SerialNumber = serialNumber ?? string.Empty,
                BatchNumber = batchNumber ?? string.Empty
            };
        }

        public void SetCountedForStage(decimal quantity, int stage)
        {
            if (quantity < 0)
                throw new DomainException("مقدار شمارش نمی‌تواند منفی باشد.");

            switch (stage)
            {
                case 1:
                    QuantityCounted1 = quantity;
                    break;
                case 2:
                    QuantityCounted2 = quantity;
                    break;
                case 3:
                    QuantityCounted3 = quantity;
                    break;
                default:
                    throw new DomainException("مرحله نامعتبر است.");
            }

            FinalCounted = quantity;
        }

        public decimal? Variance =>
            FinalCounted.HasValue ? FinalCounted.Value - QuantityBook : null;
    }
}