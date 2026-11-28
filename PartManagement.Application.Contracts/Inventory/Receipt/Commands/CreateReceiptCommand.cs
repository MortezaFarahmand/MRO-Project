using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Inventory.Receipt.DTOs;

namespace PartManagement.Application.Contracts.Inventory.Receipt.Commands
{
    public class CreateReceiptCommand
    {
        public string Number { get; set; }
        public long? OrganizationId { get; set; }
        public long StoreId { get; set; }
        public string SupplierName { get; set; }
        public string ReferenceDoc { get; set; }
        public string Note { get; set; }
        public List<CreateReceiptLineDto> Lines { get; set; } = new();
        public List<SelectListItem> Organizations { get; set; }
        public List<SelectListItem> Stores { get; set; }
        public bool IsOrganizationLocked { get; set; }
    }
}
