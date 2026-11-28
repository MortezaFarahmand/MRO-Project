using _0_Framework.Application;
using PartManagement.Application.Contracts.Inventory.Putaway.Commands;
using PartManagement.Application.Contracts.Inventory.Putaway.DTOs;
using PartManagement.Application.Contracts.Stock.DTOs;

namespace PartManagement.Application.Contracts.Inventory.Putaway
{
    public interface IPutawayApplication
    {
        List<PutAwayCandidateDto> GetCandidates(long? storeId);
        OperationResult Create(CreatePutawayCommand command);   // Draft + lines
        OperationResult Confirm(ConfirmPutawayCommand command); // Item.PutAway + Movement
        OperationResult Cancel(CancelPutawayCommand command);
        PutawayResultDto Suggest(long inventoryItemId);         // wrapper روی IPutawayService
        OperationResult CreateAndConfirm(CreatePutawayCommand command);
    }
}
