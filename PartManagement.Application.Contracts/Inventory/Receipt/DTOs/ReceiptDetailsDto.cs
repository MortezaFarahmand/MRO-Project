
namespace PartManagement.Application.Contracts.Inventory.Receipt.DTOs
{
    public class ReceiptDetailsDto
    {
        public long Id { get; set; }
        public string Number { get; set; }
        public long OrganizationId { get; set; }
        public long StoreId { get; set; }
        public string SupplierName { get; set; }
        public string ReferenceDoc { get; set; }
        public string Note { get; set; }
        public string Status { get; set; }
    }
}
