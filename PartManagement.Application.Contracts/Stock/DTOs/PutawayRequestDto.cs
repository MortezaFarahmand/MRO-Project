using PartManagement.Domain.StockAgg.StoreAgg.Enum;

namespace PartManagement.Application.Contracts.Stock.DTOs
{
    public class PutawayRequestDto
    {
        public long StoreId { get; set; }

        // مشخصات قطعه / موجودی برای ارزیابی معیارها
        public long? AtaChapterId { get; set; }
        public string? KeywordGroup { get; set; }
        public long? AircraftModelId { get; set; }
        public long? StockTypeId { get; set; }

        public bool IsHazardous { get; set; }
        public bool IsEsdSensitive { get; set; }
        public bool HasShelfLife { get; set; }

        public decimal? WeightKg { get; set; }
        public decimal? VolumeM3 { get; set; }

        /// <summary>اگر فقط Zoneهای خاص مدنظر است (مثلاً بعد از Hold)</summary>
        public List<long> CandidateZoneIds { get; set; }
        public List<ZoneType> TargetZoneTypes { get; set; }
        public long PartId { get; set; }
    }
}
