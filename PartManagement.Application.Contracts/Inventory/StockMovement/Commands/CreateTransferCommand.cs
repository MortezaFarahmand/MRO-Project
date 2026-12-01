using Microsoft.AspNetCore.Mvc.Rendering;

namespace PartManagement.Application.Contracts.Inventory.StockMovement.Commands
{
    public class CreateTransferCommand
    {
        public string MovementNumber { get; set; }
        public long PartId { get; set; }
        public long FromStoreId { get; set; }
        public long ToStoreId { get; set; }
        public decimal Quantity { get; set; }
        public string SerialNumber { get; set; }
        public string BatchNumber { get; set; }
        public long? InventoryItemId { get; set; }
        public long? OrganizationId { get; set; }
        public string Note { get; set; }
        public List<SelectListItem> Parts { get; set; }
        public List<SelectListItem> Stores { get; set; }
        public long? RelatedDocumentId { get; set; }
        public string? RelatedDocumentType { get; set; }
    }
}
