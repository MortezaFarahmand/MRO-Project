using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Domain.PartAgg.Enum;
using PartManagement.Domain.StockAgg.StoreAgg.Enum;

namespace PartManagement.Application.Contracts.Part.Commands
{
    public class CreatePartCommand
    {
        public string PartNumber { get; set; }
        public string Description { get; set; }
        public string Keyword { get; set; }
        public string Specification { get; set; }
        public PartControlType ControlType { get; set; }
        public bool IsGlobal { get; set; }
        public long? OwnerOrganizationId { get; set; }

        public long? PartTypeId { get; set; }
        public long? EquipmentTypeId { get; set; }
        public long? ClassificationId { get; set; }
        public long? PurchaseUnitId { get; set; }
        public long? StorageUnitId { get; set; }
        public long? StockPolicyId { get; set; }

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

        public string Note { get; set; }

        
        // + فیلدهای فاز ۱
        public SelectList ControlTypes { get; set; }
        public SelectList Organizations { get; set; }
        public SelectList AtaChapters { get; set; }
        public SelectList EnvironmentalClasses { get; set; }
        public SelectList PartTypes { get; set; }
        public SelectList EquipmentTypes { get; set; }
        public SelectList Classifications { get; set; }
        public SelectList Units { get; set; }
        public SelectList StockPolicies { get; set; }
        public bool IsOrganizationLocked { get; set; }
    }
}
