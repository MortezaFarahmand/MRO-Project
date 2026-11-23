using _0_Framework.Domain;
using PartManagement.Domain.PartAgg.Enum;

namespace PartManagement.Domain.PartAgg
{
    public class PartApplicability : EntityBase
    {
        public long PartId { get; private set; }
        public PartApplicabilityLevel Level { get; private set; }

        public long? AircraftTypeId { get; private set; }
        public long? AircraftModelId { get; private set; }
        public long? AircraftRegisterId { get; private set; }

        public Part Part { get; private set; }

        private PartApplicability() { }

        public static PartApplicability ForType(long partId, long aircraftTypeId)
            => new()
            {
                PartId = partId,
                Level = PartApplicabilityLevel.AircraftType,
                AircraftTypeId = aircraftTypeId
            };

        public static PartApplicability ForModel(long partId, long aircraftModelId)
            => new()
            {
                PartId = partId,
                Level = PartApplicabilityLevel.AircraftModel,
                AircraftModelId = aircraftModelId
            };

        public static PartApplicability ForRegister(long partId, long aircraftRegisterId)
            => new()
            {
                PartId = partId,
                Level = PartApplicabilityLevel.AircraftRegister,
                AircraftRegisterId = aircraftRegisterId
            };
    }
}