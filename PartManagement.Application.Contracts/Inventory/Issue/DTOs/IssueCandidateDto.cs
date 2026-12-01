namespace PartManagement.Application.Contracts.Inventory.Issue.DTOs
{
    public class IssueCandidateDto
    {
        public long InventoryItemId { get; set; }
        public long PartId { get; set; }
        public string PartNumber { get; set; }
        public string SerialNumber { get; set; }
        public string BatchNumber { get; set; }
        public decimal Quantity { get; set; }
        public long StoreId { get; set; }
        public long? ZoneId { get; set; }
        public bool NeedsPutaway { get; set; }
        public bool IssueBlockedByPutaway { get; set; }
        public string BlockReason { get; set; }
    }
}
