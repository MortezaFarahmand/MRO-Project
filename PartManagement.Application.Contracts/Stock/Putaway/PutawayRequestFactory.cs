using PartManagement.Application.Contracts.Stock.DTOs;
using PartManagement.Domain.PartAgg;
using PartManagement.Domain.PartAgg.Enum;

namespace PartManagement.Application.Stock.Services
{
    public static class PutawayRequestFactory
    {
        public static PutawayRequestDto FromPart(long storeId, Part part)
        {
            return new PutawayRequestDto
            {
                StoreId = storeId,
                AtaChapterId = part.AtaChapterId,
                KeywordGroup = part.Keyword,
                IsHazardous = part.IsHazardous,
                IsEsdSensitive = part.IsEsdSensitive,
                HasShelfLife = part.HasShelfLife,
                WeightKg = part.WeightKg,
                VolumeM3 = part.VolumeM3,
                AircraftModelId = part.Applicabilities
                    .FirstOrDefault(a => a.Level == PartApplicabilityLevel.AircraftModel)
                    ?.AircraftModelId
            };
        }
    }
}