using PartManagement.Application.Contracts.Stock.DTOs;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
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

        public static PutawayRequestDto FromInventoryItem(InventoryItem inventoryItem)
        {
            if (inventoryItem == null)
                throw new ArgumentNullException(nameof(inventoryItem));

            if (!inventoryItem.StoreId.HasValue)
                throw new InvalidOperationException("انبار مشخص نیست.");

            var part = inventoryItem.Part;

            return new PutawayRequestDto
            {
                StoreId = inventoryItem.StoreId.Value,
                PartId = inventoryItem.PartId,
                AtaChapterId = part?.AtaChapterId,
                KeywordGroup = part?.Keyword,
                IsHazardous = part?.IsHazardous ?? false,
                IsEsdSensitive = part?.IsEsdSensitive ?? false,
                HasShelfLife = part?.HasShelfLife ?? false,
                WeightKg = part?.WeightKg,
                VolumeM3 = part?.VolumeM3,
                AircraftModelId = part?.Applicabilities?
                    .FirstOrDefault(a => a.Level == PartApplicabilityLevel.AircraftModel)
                    ?.AircraftModelId
            };
        }
    }
}