using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.Transfer.Commands;
using PartManagement.Application.Contracts.Inventory.Transfer.DTOs;
using PartManagement.Domain.InventoryAgg.TransferAgg.Enums;

namespace PartManagement.Application.Contracts.Inventory.Transfer
{
    public interface IStockTransferApplication
    {
        OperationResult Create(CreateTransferCommand command);
        OperationResult Ship(ShipTransferCommand command);
        OperationResult Receive(ReceiveTransferCommand command);
        OperationResult Cancel(CancelTransferCommand command);
        List<TransferDto> Search(long? fromStoreId, long? toStoreId, StockTransferStatus? status);
        TransferDto GetDetails(long id);
    }
}
