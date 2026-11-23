using PartManagement.Domain.PartAgg.Enum;

namespace PartManagement.Application.Contracts.Part.DTOs
{
    public class PartApplicabilityItemDto
    {
        public PartApplicabilityLevel Level { get; set; }
        public long? AircraftTypeId { get; set; }
        public long? AircraftModelId { get; set; }
        public long? AircraftRegisterId { get; set; }
    }
}
