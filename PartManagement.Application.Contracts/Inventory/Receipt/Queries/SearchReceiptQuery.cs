
namespace PartManagement.Application.Contracts.Inventory.Receipt.Queries
{
    public class SearchReceiptQuery
    {
        public long? OrganizationId { get; set; }
        public long? StoreId { get; set; }
        public int? Status { get; set; }
        public string Number { get; set; }
    }
}
