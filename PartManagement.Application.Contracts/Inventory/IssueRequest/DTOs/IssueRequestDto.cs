using PartManagement.Domain.InventoryAgg.IssueRequestAgg.Enums;

namespace PartManagement.Application.Contracts.Inventory.IssueRequest.DTOs
{
    public class IssueRequestDto
    {
        public long Id { get; set; }
        public string Number { get; set; }
        public long StoreId { get; set; }
        public long? WorkOrderId { get; set; }
        public long? AircraftId { get; set; }
        public IssueRequestStatus Status { get; set; }
        public string Note { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public List<IssueRequestLineDto> Lines { get; set; } = new();
    }

    public class IssueRequestLineDto
    {
        public long Id { get; set; }
        public long PartId { get; set; }
        public decimal QuantityRequested { get; set; }
        public decimal? QuantityApproved { get; set; }
        public string Note { get; set; }
    }
}