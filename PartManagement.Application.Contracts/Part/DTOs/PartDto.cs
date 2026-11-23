using PartManagement.Domain.StockAgg.StoreAgg.Enum;

namespace PartManagement.Application.Contracts.Part.DTOs
{
    public class PartDto
    {
        public long Id { get; set; }
        public string PartNumber { get; set; }
        public string Revision { get; set; }
        public string Description { get; set; }
        public string Keyword { get; set; }
        public string Specification { get; set; }
        public string ControlType { get; set; }          // یا خود Enum
        public bool IsGlobal { get; set; }
        public long? OwnerOrganizationId { get; set; }
        public string Note { get; set; }

        public long? PartTypeId { get; set; }
        public long? EquipmentTypeId { get; set; }
        public long? ClassificationId { get; set; }
        public long? PurchaseUnitId { get; set; }
        public long? StorageUnitId { get; set; }
        public long? StockPolicyId { get; set; }

        public decimal? FloatQuantity { get; set; }
        public decimal? AveragePrice { get; set; }

        public bool IsActive { get; set; }

        public bool IsEngineRelated { get; set; }
        public bool IsUncontrolled { get; set; }

        // Classification / physical / storage (فاز ۱)
        public long? AtaChapterId { get; set; }
        public decimal? WeightKg { get; set; }
        public decimal? VolumeM3 { get; set; }
        public decimal? LengthCm { get; set; }
        public decimal? WidthCm { get; set; }
        public decimal? HeightCm { get; set; }
        public EnvironmentalClass? PreferredEnvironment { get; set; }

        public bool IsHazardous { get; set; }
        public bool IsEsdSensitive { get; set; }
        public bool HasShelfLife { get; set; }

        // در صورت نیاز می‌توانید لیست‌ها را هم اضافه کنید
        // public List<PartManufacturerDto> Manufacturers { get; set; }
        // public List<PartOrganizationDto> Organizations { get; set; }
    }
}
