// PartManagement.Domain/StockAgg/StoreAgg/StoreZone.cs
using _0_Framework.Domain;
using PartManagement.Domain.StockAgg.StoreAgg.Enum;

namespace PartManagement.Domain.StockAgg.StoreAgg
{
    public class StoreZone : EntityBase
    {
        public long StoreId { get; private set; }

        public string Code { get; private set; }
        public string Name { get; private set; }

        public ZoneType ZoneType { get; private set; }

        /// <summary>مرجع به BasicData – ATA Chapter</summary>
        public int? AtaChapterId { get; private set; }

        /// <summary>گروه کلیدواژه (Pump, Switch, ...)</summary>
        public string KeywordGroup { get; private set; }

        /// <summary>مدل/تایپ هواپیما در صورت نیاز به جداسازی چیدمان</summary>
        public long? AircraftModelId { get; private set; }

        public LocationKind? LocationKind { get; private set; }
        public EnvironmentalClass? EnvironmentalClass { get; private set; }

        // اختیاری – null یعنی «محدودیتی اعلام نشده / همه مجاز»
        public bool AllowsHazardous { get; private set; }      
        public bool SupportsEsd { get; private set; }             // Zone ضد ESD
        public bool SupportsShelfLife { get; private set; }       // مناسب FEFO / تاریخ‌دار
        public long? DefaultStockTypeId { get; private set; }     // در صورت نیاز لینک به StockType

        public decimal? MaxWeightKg { get; private set; }
        public decimal? MaxVolumeM3 { get; private set; }

        public bool IsActive { get; private set; }

        protected StoreZone() { }

        public StoreZone(
            long storeId,
            string code,
            string name,
            ZoneType zoneType,
            int? ataChapterId,
            string keywordGroup,
            long? aircraftModelId,
            LocationKind? locationKind,
            EnvironmentalClass? environmentalClass,
            decimal? maxWeightKg,
            decimal? maxVolumeM3,
            bool allowsHazardous = false,
            bool supportsEsd = false,
            bool supportsShelfLife = false,
            long? defaultStockTypeId = null)
        {
            StoreId = storeId;
            Code = code;
            Name = name;
            ZoneType = zoneType;
            AtaChapterId = ataChapterId;
            KeywordGroup = keywordGroup;
            AircraftModelId = aircraftModelId;
            LocationKind = locationKind;
            EnvironmentalClass = environmentalClass;
            MaxWeightKg = maxWeightKg;
            MaxVolumeM3 = maxVolumeM3;
            AllowsHazardous = allowsHazardous;
            SupportsEsd = supportsEsd;
            SupportsShelfLife = supportsShelfLife;
            DefaultStockTypeId = defaultStockTypeId;
            IsActive = true;
        }

        public void Edit(
            string name,
            string code,
            ZoneType zoneType,
            int? ataChapterId,
            string keywordGroup,
            long? aircraftModelId,
            LocationKind? locationKind,
            EnvironmentalClass? environmentalClass,
            decimal? maxWeightKg,
            decimal? maxVolumeM3,
            bool allowsHazardous,
            bool supportsEsd,
            bool supportsShelfLife,
            long? defaultStockTypeId)
        {
            Name = name;
            Code = code;
            ZoneType = zoneType;
            AtaChapterId = ataChapterId;
            KeywordGroup = keywordGroup;
            AircraftModelId = aircraftModelId;
            LocationKind = locationKind;
            EnvironmentalClass = environmentalClass;
            MaxWeightKg = maxWeightKg;
            MaxVolumeM3 = maxVolumeM3;
            AllowsHazardous = allowsHazardous;
            SupportsEsd = supportsEsd;
            SupportsShelfLife = supportsShelfLife;
            DefaultStockTypeId = defaultStockTypeId;
        }

        public void Activate() => IsActive = true;

        public void Deactivate() => IsActive = false;

        /// <summary>
        /// آیا این Zone برای Hold بعد از دریافت مناسب است؟
        /// </summary>
        public bool IsReceivingHold =>
            ZoneType == ZoneType.ReceivingHold || ZoneType == ZoneType.Quarantine;

        private static string NormalizeRequired(string value, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new System.ArgumentException("مقدار الزامی است.", paramName);
            return value.Trim();
        }

        private static string NormalizeOptional(string value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}