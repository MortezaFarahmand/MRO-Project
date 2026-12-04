using _0_Framework.Domain;

namespace PartManagement.Domain.InventoryAgg.AdjustmentAgg
{
    public class StockAdjustmentLine : EntityBase 
    {
        public long AdjustmentId { get; private set; }
        public long InventoryItemId { get; private set; }
        public long PartId { get; private set; }
        public decimal QuantityBefore { get; private set; }
        public decimal QuantityAfter { get; private set; }
        public decimal QuantityDelta { get; private set; } // After - Before
        public string SerialNumber { get; private set; }
        public string BatchNumber { get; private set; }

        protected StockAdjustmentLine() { }

        public static StockAdjustmentLine Create(
            long inventoryItemId, long partId,
            decimal qtyBefore, decimal qtyAfter,
            string serial, string batch)
        {
            return new StockAdjustmentLine
            {
                InventoryItemId = inventoryItemId,
                PartId = partId,
                QuantityBefore = qtyBefore,
                QuantityAfter = qtyAfter,
                QuantityDelta = qtyAfter - qtyBefore,
                SerialNumber = serial ?? string.Empty,
                BatchNumber = batch ?? string.Empty
            };
        }
    }
}