
namespace PartManagement.Application.Contracts.Inventory.Receipt.DTOs
{
    public class ReceiptLineDto
    {
        public long Id { get; set; }
        public int LineNo { get; set; }
        public long PartId { get; set; }
        public string PartNumber { get; set; }
        public decimal QtyExpected { get; set; }
        public decimal QtyAccepted { get; set; }
        public string Unit { get; set; }
        public string SerialNumber { get; set; }
        public string BatchNumber { get; set; }
        public string Status { get; set; }
        public long? TargetZoneId { get; set; }
    }
}
