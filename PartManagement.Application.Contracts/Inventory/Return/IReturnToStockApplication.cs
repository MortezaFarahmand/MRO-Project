using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.Return.Commands;
using PartManagement.Application.Contracts.Inventory.Return.DTOs;

namespace PartManagement.Application.Contracts.Inventory.Return
{
    public interface IReturnToStockApplication
    {
        OperationResult Return(ReturnToStockCommand command);
        List<ReturnableItemDto> GetReturnableItems(long? storeId);
    }
}
