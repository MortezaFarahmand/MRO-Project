using System.Collections.Generic;
using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.Scrap.Commands;
using PartManagement.Application.Contracts.Inventory.Scrap.DTOs;
using PartManagement.Domain.InventoryAgg.ScrapAgg.Enums;

namespace PartManagement.Application.Contracts.Inventory.Scrap
{
    public interface IStockScrapApplication
    {
        OperationResult Create(CreateScrapCommand command);
        OperationResult Confirm(ConfirmScrapCommand command);
        OperationResult Cancel(CancelScrapCommand command);
        List<ScrapDto> Search(long? storeId, StockScrapStatus? status);
        ScrapDto GetDetails(long id);
    }
}