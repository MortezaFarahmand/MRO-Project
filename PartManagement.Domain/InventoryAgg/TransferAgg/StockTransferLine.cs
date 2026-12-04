using _0_Framework.Domain;

namespace PartManagement.Domain.InventoryAgg.TransferAgg
{
    public class StockTransferLine : EntityBase
    {
        public long TransferId { get; private set; }
        public long InventoryItemId { get; private set; }
        public long PartId { get; private set; }
        public decimal Quantity { get; private set; }
        public string SerialNumber { get; private set; }
        public string BatchNumber { get; private set; }

        protected StockTransferLine() { }

        public static StockTransferLine Create(
            long inventoryItemId, long partId, decimal quantity,
            string serial, string batch)
        {
            return new StockTransferLine
            {
                InventoryItemId = inventoryItemId,
                PartId = partId,
                Quantity = quantity,
                SerialNumber = serial ?? string.Empty,
                BatchNumber = batch ?? string.Empty
            };
        }
    }
}