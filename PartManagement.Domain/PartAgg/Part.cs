using _0_Framework.Domain;
using PartManagement.Domain.PartAgg.Enum;
using PartManagement.Domain.PartAgg.Events;
using PartManagement.Domain.StockAgg.StoreAgg.Enum;

namespace PartManagement.Domain.PartAgg
{
    public class Part : AggregateRoot
    {
        // ========================================
        // ۱. Properties
        // ========================================
        public string PartNumber { get; private set; }
        public string? Revision { get; private set; }
        public string Description { get; private set; }
        public string? Keyword { get; private set; }
        public string? Specification { get; private set; }

        public PartControlType ControlType { get; private set; }
        public bool IsEngineRelated { get; private set; }
        public bool IsUncontrolled { get; private set; }

        public long? OwnerOrganizationId { get; private set; }
        public bool IsGlobal { get; private set; }

        public long? PartTypeId { get; private set; }
        public long? EquipmentTypeId { get; private set; }
        public long? ClassificationId { get; private set; }
        public long? PurchaseUnitId { get; private set; }
        public long? StorageUnitId { get; private set; }
        public long? StockPolicyId { get; private set; }

        public decimal? FloatQuantity { get; private set; }
        public decimal? AveragePrice { get; private set; }
        public string? Note { get; private set; }

        // Classification / physical / storage (فاز ۱)
        public long? AtaChapterId { get; private set; }
        public decimal? WeightKg { get; private set; }
        public decimal? VolumeM3 { get; private set; }
        public decimal? LengthCm { get; private set; }
        public decimal? WidthCm { get; private set; }
        public decimal? HeightCm { get; private set; }
        public EnvironmentalClass? PreferredEnvironment { get; private set; }
        public bool IsActive { get; private set; } = true;

        public bool IsHazardous { get; private set; }
        public bool IsEsdSensitive { get; private set; }
        public bool HasShelfLife { get; private set; }

        // Collections
        public ICollection<PartManufacturer> Manufacturers { get; private set; } = new List<PartManufacturer>();
        public ICollection<PartUtilisation> Utilisations { get; private set; } = new List<PartUtilisation>();
        public ICollection<PartOrganization> Organizations { get; private set; } = new List<PartOrganization>();
        public ICollection<PartHierarchy> Children { get; private set; } = new List<PartHierarchy>();
        public ICollection<PartHierarchy> Parents { get; private set; } = new List<PartHierarchy>();
        public ICollection<PartApplicability> Applicabilities { get; private set; } = new List<PartApplicability>();

        // ========================================
        // ۲. Constructor خصوصی (EF)
        // ========================================
        private Part() { }

        // ========================================
        // ۳. Factory Method
        // ========================================
        public static Part Create(
            string partNumber,
            string description,
            string keyword,
            string specification,
            PartControlType controlType,
            bool isGlobal,
            long? ownerOrganizationId,
            long createdBy,
            string note)
        {
            if (string.IsNullOrWhiteSpace(partNumber))
                throw new DomainException("شماره قطعه الزامی است");

            if (!isGlobal && ownerOrganizationId == null)
                throw new DomainException("قطعه غیرجهانی باید سازمان مالک داشته باشد");

            var part = new Part
            {
                PartNumber = partNumber.Trim().ToUpper(),
                Description = description?.Trim(),
                Keyword = keyword?.Trim(),
                Specification = specification.Trim(),
                ControlType = controlType,
                IsGlobal = isGlobal,
                OwnerOrganizationId = isGlobal ? null : ownerOrganizationId,
                CreatedBy = createdBy,
                Note = note?.Trim(),
                IsHazardous = false,
                IsEsdSensitive = false,
                HasShelfLife = false
            };

            return part;
        }

        public void RaiseCreatedEvent()
        {
            AddDomainEvent(new PartCreatedEvent(
                Id, PartNumber, Description, IsGlobal, OwnerOrganizationId));
        }

        // ========================================
        // ۴. ویرایش اصلی
        // ========================================
        public void Edit(
            string description,
            string keyword,
            string specification,
            string note,
            long modifiedBy)
        {
            Description = description?.Trim();
            Keyword = keyword?.Trim();
            Specification = specification?.Trim();
            Note = note?.Trim();

            ModifiedAt = DateTime.UtcNow;
            ModifiedBy = modifiedBy;

            AddDomainEvent(new PartEditedEvent(Id, PartNumber));
        }

        public void MakeGlobal(long modifiedBy)
        {
            if (IsGlobal)
                return;

            IsGlobal = true;
            OwnerOrganizationId = null;

            ModifiedAt = DateTime.UtcNow;
            ModifiedBy = modifiedBy;

            AddDomainEvent(new PartMadeGlobalEvent(Id, PartNumber));
        }

        public void ChangePartNumber(string newPartNumber, long modifiedBy)
        {
            if (string.IsNullOrWhiteSpace(newPartNumber))
                throw new DomainException("شماره قطعه الزامی است.");

            var normalized = newPartNumber.Trim().ToUpper();
            if (PartNumber == normalized)
                return;

            PartNumber = normalized;
            ModifiedAt = DateTime.UtcNow;
            ModifiedBy = modifiedBy;

            AddDomainEvent(new PartEditedEvent(Id, PartNumber));
        }

        public void Activate(long modifiedBy)
        {
            if (IsActive) return;
            IsActive = true;
            ModifiedAt = DateTime.UtcNow;
            ModifiedBy = modifiedBy;
        }

        public void Deactivate(long modifiedBy)
        {
            if (!IsActive) return;
            IsActive = false;
            ModifiedAt = DateTime.UtcNow;
            ModifiedBy = modifiedBy;
        }

        // ========================================
        // ۴-ب. فاز ۱: Classification / Physical / Storage
        // ========================================
        public void SetClassification(long? ataChapterId, string keyword)
        {
            AtaChapterId = ataChapterId;
            if (!string.IsNullOrWhiteSpace(keyword))
                Keyword = keyword.Trim();
        }

        public void SetStorageAndPhysical(
            decimal? weightKg,
            decimal? volumeM3,
            decimal? lengthCm,
            decimal? widthCm,
            decimal? heightCm,
            EnvironmentalClass? preferredEnvironment,
            bool isHazardous,
            bool isEsdSensitive,
            bool hasShelfLife)
        {
            if (weightKg.HasValue && weightKg < 0)
                throw new DomainException("وزن نمی‌تواند منفی باشد.");
            if (volumeM3.HasValue && volumeM3 < 0)
                throw new DomainException("حجم نمی‌تواند منفی باشد.");

            WeightKg = weightKg;
            VolumeM3 = volumeM3;
            LengthCm = lengthCm;
            WidthCm = widthCm;
            HeightCm = heightCm;
            PreferredEnvironment = preferredEnvironment;
            IsHazardous = isHazardous;
            IsEsdSensitive = isEsdSensitive;
            HasShelfLife = hasShelfLife;
        }

        public void SetControlFlags(bool isEngineRelated, bool isUncontrolled)
        {
            IsEngineRelated = isEngineRelated;
            IsUncontrolled = isUncontrolled;
        }

        public void SetReferences(
            long? partTypeId,
            long? equipmentTypeId,
            long? classificationId,
            long? purchaseUnitId,
            long? storageUnitId,
            long? stockPolicyId)
        {
            PartTypeId = partTypeId;
            EquipmentTypeId = equipmentTypeId;
            ClassificationId = classificationId;
            PurchaseUnitId = purchaseUnitId;
            StorageUnitId = storageUnitId;
            StockPolicyId = stockPolicyId;
        }

        // ========================================
        // ۴-ج. فاز ۱: Applicability (Type / Model / Register)
        // ========================================
        public void AddApplicability(PartApplicability item)
        {
            if (item == null)
                return;

            var exists = Applicabilities.Any(x =>
                x.Level == item.Level &&
                x.AircraftTypeId == item.AircraftTypeId &&
                x.AircraftModelId == item.AircraftModelId &&
                x.AircraftRegisterId == item.AircraftRegisterId);

            if (exists)
                throw new DomainException("این Applicability تکراری است.");

            Applicabilities.Add(item);
        }

        public void RemoveApplicability(long applicabilityId)
        {
            var item = Applicabilities.FirstOrDefault(x => x.Id == applicabilityId);
            if (item == null)
                throw new DomainException("Applicability یافت نشد.");

            Applicabilities.Remove(item);
        }

        public void ClearApplicabilities()
        {
            Applicabilities.Clear();
        }

        // ========================================
        // ۵. سازنده‌ها (Manufacturer)
        // ========================================
        public void AddManufacturer(long manufacturerId, bool isPrimary, string note)
        {
            if (Manufacturers.Any(x => x.ManufacturerId == manufacturerId))
                throw new DomainException("این سازنده قبلاً برای این قطعه ثبت شده است");

            if (isPrimary)
            {
                foreach (var manufacturer in Manufacturers)
                    manufacturer.SetAsSecondary();
            }

            var partManufacturer = PartManufacturer.Create(Id, manufacturerId, isPrimary, note);
            Manufacturers.Add(partManufacturer);
        }

        public void RemoveManufacturer(long manufacturerId)
        {
            var manufacturer = Manufacturers.FirstOrDefault(x => x.ManufacturerId == manufacturerId);
            if (manufacturer == null)
                throw new DomainException("سازنده مورد نظر یافت نشد");

            Manufacturers.Remove(manufacturer);
        }

        public void SetPrimaryManufacturer(long manufacturerId)
        {
            var manufacturer = Manufacturers.FirstOrDefault(x => x.ManufacturerId == manufacturerId);
            if (manufacturer == null)
                throw new DomainException("سازنده مورد نظر یافت نشد");

            foreach (var item in Manufacturers)
                item.SetAsSecondary();

            manufacturer.SetAsPrimary();
        }

        // ========================================
        // ۶. Hierarchy
        // ========================================
        public void AddChild(
            long childPartId,
            decimal quantity,
            int level,
            PartRelationType relationType)
        {
            if (childPartId == Id)
                throw new DomainException("قطعه نمی‌تواند فرزند خودش باشد");

            if (Children.Any(x => x.ChildPartId == childPartId))
                throw new DomainException("این قطعه قبلاً به عنوان فرزند ثبت شده است");

            if (quantity <= 0)
                throw new DomainException("تعداد باید بزرگ‌تر از صفر باشد");

            var hierarchy = PartHierarchy.Create(Id, childPartId, quantity, level, relationType);
            Children.Add(hierarchy);

            AddDomainEvent(new PartHierarchyChangedEvent(Id));
        }

        public void RemoveChild(long childPartId)
        {
            var child = Children.FirstOrDefault(x => x.ChildPartId == childPartId);
            if (child == null)
                throw new DomainException("فرزند مورد نظر یافت نشد");

            Children.Remove(child);
            AddDomainEvent(new PartHierarchyChangedEvent(Id));
        }

        public void UpdateChildQuantity(long childPartId, decimal newQuantity)
        {
            var child = Children.FirstOrDefault(x => x.ChildPartId == childPartId);
            if (child == null)
                throw new DomainException("فرزند مورد نظر یافت نشد");

            child.UpdateQuantity(newQuantity);
            AddDomainEvent(new PartHierarchyChangedEvent(Id));
        }

        // ========================================
        // ۷. مجوز سازمان‌ها
        // ========================================
        public void AddOrganizationPermission(
            long organizationId,
            bool isOwner,
            bool canUse = true,
            bool canPurchase = false,
            bool canSell = false,
            bool canRepair = false,
            bool canLease = false,
            bool canShip = false,
            string note = null)
        {
            if (Organizations.Any(x => x.OrganizationId == organizationId))
                throw new DomainException("این سازمان قبلاً برای این قطعه ثبت شده است");

            var permission = PartOrganization.Create(
                Id,
                organizationId,
                isOwner,
                canUse,
                canPurchase,
                canSell,
                canRepair,
                canLease,
                canShip,
                note);

            Organizations.Add(permission);

            AddDomainEvent(new PartOrganizationPermissionChangedEvent(Id, organizationId));
        }

        public void UpdateOrganizationPermission(
            long organizationId,
            bool canUse,
            bool canPurchase,
            bool canSell,
            bool canRepair,
            bool canLease,
            bool canShip)
        {
            var permission = Organizations.FirstOrDefault(x => x.OrganizationId == organizationId);
            if (permission == null)
                throw new DomainException("مجوز این سازمان یافت نشد");

            permission.UpdatePermissions(canUse, canPurchase, canSell, canRepair, canLease, canShip);

            AddDomainEvent(new PartOrganizationPermissionChangedEvent(Id, organizationId));
        }

        public void RemoveOrganizationPermission(long organizationId)
        {
            var permission = Organizations.FirstOrDefault(x => x.OrganizationId == organizationId);
            if (permission == null)
                throw new DomainException("مجوز این سازمان یافت نشد");

            if (permission.IsOwner)
                throw new DomainException("نمی‌توان مجوز سازمان مالک را حذف کرد");

            Organizations.Remove(permission);

            AddDomainEvent(new PartOrganizationPermissionChangedEvent(Id, organizationId));
        }

        // ========================================
        // ۸. متدهای کمکی
        // ========================================
        public void SetFloatQuantity(decimal? floatQuantity)
        {
            if (floatQuantity.HasValue && floatQuantity < 0)
                throw new DomainException("مقدار Float نمی‌تواند منفی باشد");

            FloatQuantity = floatQuantity;
        }

        public void SetAveragePrice(decimal? averagePrice)
        {
            if (averagePrice.HasValue && averagePrice < 0)
                throw new DomainException("قیمت میانگین نمی‌تواند منفی باشد");

            AveragePrice = averagePrice;
        }

        public void SetNote(string note)
        {
            Note = note?.Trim();
        }

        public void SetRevision(string revision)
        {
            Revision = string.IsNullOrWhiteSpace(revision) ? null : revision.Trim();
        }
    }
}