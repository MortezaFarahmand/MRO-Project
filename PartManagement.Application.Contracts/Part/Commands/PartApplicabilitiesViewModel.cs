
using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Part.DTOs;

namespace PartManagement.Application.Contracts.Part.Commands
{
    public class PartApplicabilitiesViewModel
    {
        public long PartId { get; set; }
        public string PartNumber { get; set; }
        public string Description { get; set; }
        public List<PartApplicabilityItemDto> Items { get; set; } = new();
        public SelectList AircraftTypes { get; set; }
        public SelectList AircraftModels { get; set; }
        public SelectList AircraftRegisters { get; set; }
    }
}
