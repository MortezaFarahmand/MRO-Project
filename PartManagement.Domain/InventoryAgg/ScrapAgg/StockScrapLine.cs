using _0_Framework.Domain;

namespace PartManagement.Domain.InventoryAgg.ScrapAgg
{
    public class StockScrapLine : EntityBase
    {
        public long ScrapId { get; private set; }
        public long InventoryItemId { get; private set; }
        public long PartId { get; private set; }
        public decimal Quantity { get; private set; }
        public string? SerialNumber { get; private set; }
        public string? BatchNumber { get; private set; }

        protected StockScrapLine()
        {
        }

        public static StockScrapLine Create(
            long inventoryItemId,
            long partId,
            decimal quantity,
            string serialNumber,
            string batchNumber)
        {
            if (inventoryItemId <= 0)
                throw new Exception("شناسه موجودی نامعتبر است.");
            if (partId <= 0)
                throw new Exception("شناسه قطعه نامعتبر است.");
            if (quantity <= 0)
                throw new Exception("مقدار اسقاط باید بزرگ‌تر از صفر باشد.");

            return new StockScrapLine
            {
                InventoryItemId = inventoryItemId,
                PartId = partId,
                Quantity = quantity,
                SerialNumber = serialNumber ?? string.Empty,
                BatchNumber = batchNumber ?? string.Empty
            };
        }
    }
}