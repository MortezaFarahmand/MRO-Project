using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PartManagement.Application.Contracts.Inventory.StockMovement.Queries;
using System.Collections.Generic;

namespace ServiceHost.Areas.Administration.Pages.Part.Inventory.StockMovements.Movements
{
    public class IndexModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public long? InventoryItemId { get; set; }

        [BindProperty(SupportsGet = true)]
        public long? StoreId { get; set; }

        public List<StockMovementHistoryDto> Movements { get; set; } = new List<StockMovementHistoryDto>();

        private readonly IStockMovementQuery _stockMovementQuery;

        public IndexModel(IStockMovementQuery stockMovementQuery)
        {
            _stockMovementQuery = stockMovementQuery;
        }

        public void OnGet()
        {
            Movements = _stockMovementQuery.Search(new StockMovementHistoryQueryModel
            {
                InventoryItemId = InventoryItemId,
                StoreId = StoreId,
                Take = 150
            }) ?? new List<StockMovementHistoryDto>();
        }
    }
}