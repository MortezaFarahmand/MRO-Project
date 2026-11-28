
namespace PartManagement.Application.Contracts.Inventory.Putaway.Commands
{
    public class PutAwayLineInput
    {
        public long InventoryItemId { get; set; }
        public long ToZoneId { get; set; }
        public bool UsedSystemSuggestion { get; set; }
        public long? SuggestedZoneId { get; set; }
    }
}
