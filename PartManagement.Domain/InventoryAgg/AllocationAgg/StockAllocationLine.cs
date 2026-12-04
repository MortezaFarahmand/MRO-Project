using _0_Framework.Domain;

namespace PartManagement.Domain.InventoryAgg.AllocationAgg
{
    public class StockAllocationLine : EntityBase
    {
        public long AllocationId { get; private set; }
        public long InventoryItemId { get; private set; }
        public long PartId { get; private set; }
        public decimal Quantity { get; private set; }
        public string SerialNumber { get; private set; }
        public string BatchNumber { get; private set; }

        protected StockAllocationLine()
        {
        }

        public static StockAllocationLine Create(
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
                throw new Exception("مقدار رزرو باید بزرگ‌تر از صفر باشد.");

            return new StockAllocationLine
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