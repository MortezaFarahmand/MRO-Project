using _0_Framework.Application;
using PartManagement.Application.Contracts.Part.Commands;
using PartManagement.Application.Contracts.Part.DTOs;
using PartManagement.Application.Contracts.Part.Queries;
namespace PartManagement.Application.Contracts.Part
{
    public interface IPartApplication
    {
        // Commands
        OperationResult Create(CreatePartCommand command);
        OperationResult Edit(EditPartCommand command);
        OperationResult CloneGlobalForOrganization(long globalPartId);
        OperationResult MakeGlobal(MakePartGlobalCommand command);
        OperationResult AddManufacturer(AddPartManufacturerCommand command);
        OperationResult AddChild(AddPartChildCommand command);
        OperationResult AddOrganization(AddPartOrganizationCommand command);
        OperationResult SetApplicabilities(SetPartApplicabilitiesCommand command);
        // Queries
        PartDto GetById(long id);
        PartDto GetByPartNumber(string partNumber);
        List<PartDto> Search(SearchPartsQuery query);
        List<PartApplicabilityItemDto> GetApplicabilities(long partId);
        OperationResult Deactivate(DeactivatePartCommand deactivatePartCommand);
        OperationResult Activate(ActivatePartCommand activatePartCommand);
    }
}
