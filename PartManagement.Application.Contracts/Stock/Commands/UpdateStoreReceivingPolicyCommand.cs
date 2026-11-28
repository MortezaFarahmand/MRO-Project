using PartManagement.Domain.StockAgg.StoreAgg.Enum;

namespace PartManagement.Application.Contracts.Stock.Commands
{
    public class UpdateStoreReceivingPolicyCommand
    {
        public long StoreId { get; set; }
        public InspectionMode InspectionMode { get; set; }
        public int? InspectionDeadlineHours { get; set; }
        public bool AllowOneStepReceiveAndInspect { get; set; }
        public long? DefaultReceivingHoldZoneId { get; set; }
        public PutawayEnforcement PutawayAfterReceipt { get; set; }
    }
}
