using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PartManagement.Application.Contracts.Inventory.InventoryItem.Queries;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.InventoryItems.ItemProfile
{
    public class IndexModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public InventoryItemProfileQueryModel Query { get; set; } = new InventoryItemProfileQueryModel();

        public InventoryItemProfileDto Profile { get; set; }
        public string ErrorMessage { get; set; }

        private readonly IInventoryItemQuery _inventoryItemQuery;

        public IndexModel(IInventoryItemQuery inventoryItemQuery)
        {
            _inventoryItemQuery = inventoryItemQuery;
        }

        public void OnGet()
        {
            var hasCriteria =
                (Query.InventoryItemId.HasValue && Query.InventoryItemId.Value > 0)
                || !string.IsNullOrWhiteSpace(Query.SerialNumber)
                || !string.IsNullOrWhiteSpace(Query.PartNumber);

            if (!hasCriteria)
                return;

            Profile = _inventoryItemQuery.FindProfile(Query);

            if (Profile == null)
                ErrorMessage = "قلمی با این مشخصات یافت نشد یا به سازمان شما تعلق ندارد.";
        }
    }
}
