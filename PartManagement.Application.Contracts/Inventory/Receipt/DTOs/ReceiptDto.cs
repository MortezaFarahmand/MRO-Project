
namespace PartManagement.Application.Contracts.Inventory.Receipt.DTOs
{
    public class ReceiptDto
    {
        public long Id { get; set; }
        public string Number { get; set; }
        public long OrganizationId { get; set; }
        public long StoreId { get; set; }
        public string StireName { get; set; }
        public string Status { get; set; }
        public string SupplierName { get; set; }
        public string ReferenceDoc { get; set; }
        public DateTime? ReceivedAt { get; set; }
        public string Note { get; set; }
        public bool IsActive { get; set; }
        public List<ReceiptLineDto> Lines { get; set; } = new();
        public string StoreName { get; set; }

        /// <summary>آخرین/بازترین وضعیت بازرسی مرتبط با سند</summary>
        public string InspectionStatus { get; set; }

        /// <summary>آیا حداقل یک خط Rejected دارد؟</summary>
        public bool HasRejectedLine { get; set; }

        /// <summary>شناسه اولین بازرسی باز (برای لینک مستقیم Wizard)</summary>
        public long? OpenInspectionResultId { get; set; }
    }
}
