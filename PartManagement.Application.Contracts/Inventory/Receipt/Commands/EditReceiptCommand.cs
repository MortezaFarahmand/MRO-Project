using Microsoft.AspNetCore.Mvc.Rendering;

namespace PartManagement.Application.Contracts.Inventory.Receipt.Commands
{
    public class EditReceiptCommand
    {
        public long Id { get; set; }
        public string Number { get; set; }
        public long StoreId { get; set; }
        public string SupplierName { get; set; }
        public string ReferenceDoc { get; set; }
        public string Note { get; set; }

        // فقط برای UI
        public List<SelectListItem> Stores { get; set; } = new();
    }
}
