using PartManagement.Application.Contracts.Part.DTOs;

namespace PartManagement.Application.Contracts.Part.Commands
{
    public class SetPartApplicabilitiesCommand
    {
        public long PartId { get; set; }
        public List<PartApplicabilityItemDto> Items { get; set; } = new();
    }
}