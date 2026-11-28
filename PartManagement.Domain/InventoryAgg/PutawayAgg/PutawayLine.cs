using _0_Framework.Domain;

namespace PartManagement.Domain.InventoryAgg.PutawayAgg
{
    public class PutawayLine : EntityBase
    {
        public long PutawayId { get; private set; }
        public long InventoryItemId { get; private set; }
        public long PartId { get; private set; }
        public decimal Quantity { get; private set; }
        public long? FromZoneId { get; private set; }
        public long ToZoneId { get; private set; }
        public string SerialNumber { get; private set; }
        public string BatchNumber { get; private set; }
        public bool UsedSystemSuggestion { get; private set; }
        public long? SuggestedZoneId { get; private set; }

        protected PutawayLine() { }

        public static PutawayLine Create(
            long inventoryItemId,
            long partId,
            decimal qty,
            long? fromZoneId,
            long toZoneId,
            string serial,
            string batch,
            bool usedSuggestion,
            long? suggestedZoneId)
        {
            if (toZoneId <= 0) throw new ArgumentException("زون مقصد الزامی است.");
            if (qty <= 0) throw new ArgumentException("مقدار نامعتبر است.");

            return new PutawayLine
            {
                InventoryItemId = inventoryItemId,
                PartId = partId,
                Quantity = qty,
                FromZoneId = fromZoneId,
                ToZoneId = toZoneId,
                SerialNumber = serial ?? string.Empty,
                BatchNumber = batch ?? string.Empty,
                UsedSystemSuggestion = usedSuggestion,
                SuggestedZoneId = suggestedZoneId
            };
        }
    }
}
