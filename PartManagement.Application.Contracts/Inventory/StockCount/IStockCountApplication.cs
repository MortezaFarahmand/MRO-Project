using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.StockCount.Commands;
using PartManagement.Application.Contracts.Inventory.StockCount.DTOs;
using PartManagement.Domain.InventoryAgg.StockCountAgg.Enum;

namespace PartManagement.Application.Contracts.Inventory.StockCount
{
    public interface IStockCountApplication
    {
        OperationResult Create(CreateStockCountCommand command);
        OperationResult Save(SaveStockCountCommand command);
        OperationResult Confirm(ConfirmStockCountCommand command);
        StockCountDto GetOpen(long storeId);
        StockCountDto GetDetails(long id);
        List<StockCountDto> Search(long? storeId, StockCountStatus? status);
        OperationResult AdvanceStage(long stockCountId);
        OperationResult SetOverride(long stockCountId, string note);
        OperationResult Cancel(long stockCountId);
    }
}
