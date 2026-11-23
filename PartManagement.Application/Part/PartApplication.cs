using _0_Framework.Application;
using _0_Framework.Domain;
using Microsoft.AspNetCore.Mvc;
using PartManagement.Application.Contracts.Part;
using PartManagement.Application.Contracts.Part.Commands;
using PartManagement.Application.Contracts.Part.DTOs;
using PartManagement.Application.Contracts.Part.Queries;
using PartManagement.Domain.PartAgg;
using PartManagement.Domain.PartAgg.Enum;

namespace PartManagement.Application
{
    public class PartApplication : IPartApplication
    {
        private readonly IPartRepository _partRepository;
        private readonly IDomainEventDispatcher _dispatcher;
        private readonly IAuthHelper _authHelper;

        public PartApplication(
            IPartRepository partRepository,
            IDomainEventDispatcher dispatcher,
            IAuthHelper authHelper)
        {
            _partRepository = partRepository;
            _dispatcher = dispatcher;
            _authHelper = authHelper;
        }

        // ==================== Commands ====================

        public OperationResult Create(CreatePartCommand command)
        {
            var isAdmin = _authHelper.CurrentAccountIsAdmin();
            var currentOrgId = _authHelper.CurrentAccountOrganizationId();

            if (!isAdmin)
            {
                command.IsGlobal = false;
                command.OwnerOrganizationId = currentOrgId;
            }

            if (command.IsGlobal && !isAdmin)
                return new OperationResult().Failed("فقط ادمین سیستم می‌تواند قطعه را Global کند.");

            if (!command.IsGlobal && !command.OwnerOrganizationId.HasValue)
                return new OperationResult().Failed("سازمان مالک الزامی است.");

            if (_partRepository.ExistsInScope(
                    command.PartNumber,
                    command.IsGlobal,
                    command.OwnerOrganizationId))
            {
                return new OperationResult().Failed(command.IsGlobal
                    ? "این Part Number به‌صورت Global قبلاً ثبت شده است."
                    : "این Part Number برای این سازمان قبلاً ثبت شده است.");
            }

            var part = Domain.PartAgg.Part.Create(
                command.PartNumber,
                command.Description,
                command.Keyword,
                command.Specification,
                command.ControlType,
                command.IsGlobal,
                command.OwnerOrganizationId,
                _authHelper.CurrentAccountId(),
                command.Note);

            part.SetStorageAndPhysical(command.WeightKg, command.VolumeM3,
                command.LengthCm, command.WidthCm, command.HeightCm,
                command.PreferredEnvironment,command.IsHazardous,
                command.IsEsdSensitive, command.HasShelfLife);

            part.SetClassification(command.AtaChapterId, command.Keyword);

            _partRepository.Create(part);
            _partRepository.SaveChanges();

            part.RaiseCreatedEvent();
            _dispatcher.DispatchEvents(part.DomainEvents);
            part.ClearDomainEvents();

            return new OperationResult().Succeeded("قطعه با موفقیت ثبت شد");
        }

        public OperationResult Edit(EditPartCommand command)
        {
            var part = _partRepository.Get(command.Id);
            if (part == null)
                return new OperationResult().Failed("قطعه یافت نشد");

            part.Edit(command.Description, command.Keyword, command.Specification,
                command.Note, _authHelper.CurrentAccountId());

            part.SetStorageAndPhysical(command.WeightKg, command.VolumeM3,
                command.LengthCm, command.WidthCm, command.HeightCm,
                command.PreferredEnvironment, command.IsHazardous,
                command.IsEsdSensitive, command.HasShelfLife);

            part.SetClassification(command.AtaChapterId, command.Keyword);

            _partRepository.SaveChanges();

            _dispatcher.DispatchEvents(part.DomainEvents);
            part.ClearDomainEvents();

            return new OperationResult().Succeeded();
        }

        public OperationResult CloneGlobalForOrganization(long globalPartId)
        {
            var result = new OperationResult();

            if (_authHelper.CurrentAccountIsAdmin())
                return result.Failed("ادمین سیستم نیازی به کپی سازمانی ندارد. همان قطعه Global را ویرایش کنید.");

            var orgId = _authHelper.CurrentAccountOrganizationId();
            if (!orgId.HasValue)
                return result.Failed("سازمان کاربر مشخص نیست.");

            var source = _partRepository.GetWithDetails(globalPartId);
            if (source == null)
                return result.Failed("قطعه یافت نشد.");

            if (!source.IsGlobal)
                return result.Failed("فقط از قطعه Global می‌توان نسخه سازمانی ساخت.");

            if (_partRepository.ExistsInScope(source.PartNumber, isGlobal: false, ownerOrganizationId: orgId))
                return result.Failed("نسخه سازمانی این Part Number از قبل برای سازمان شما ثبت شده است.");

            var clone = Domain.PartAgg.Part.Create(
                source.PartNumber,
                source.Description,
                source.Keyword,
                source.Specification,
                source.ControlType,
                isGlobal: false,
                ownerOrganizationId: orgId,
                createdBy: _authHelper.CurrentAccountId(), // اگر متد دیگری داری همان را بگذار
                note: source.Note);

            clone.SetClassification(source.AtaChapterId, source.Keyword);
            clone.SetStorageAndPhysical(
                source.WeightKg,
                source.VolumeM3,
                source.LengthCm,
                source.WidthCm,
                source.HeightCm,
                source.PreferredEnvironment,
                source.IsHazardous,
                source.IsEsdSensitive,
                source.HasShelfLife);

            // در صورت نیاز:
            // clone.SetReferences(...);
            // clone.SetRevision(source.Revision);

            _partRepository.Create(clone);
            _partRepository.SaveChanges();

            clone.RaiseCreatedEvent();
            _dispatcher.DispatchEvents(clone.DomainEvents);
            clone.ClearDomainEvents();

            return result.Succeeded("نسخه سازمانی Part Number با موفقیت ثبت شد. می‌توانید Applicability و تنظیمات را ویرایش کنید.");
        }

        public OperationResult MakeGlobal(MakePartGlobalCommand command)
        {
            var part = _partRepository.Get(command.Id);
            if (part == null)
                return new OperationResult().Failed("قطعه یافت نشد");

            if (!_authHelper.CurrentAccountIsAdmin())
                return new OperationResult().Failed("دسترسی غیرمجاز.");

            // قبل از Global: اگر PN گلوبال دیگری با همین شماره هست → خطا
            if (_partRepository.ExistsInScope(part.PartNumber, isGlobal: true, ownerOrganizationId: null, excludeId: part.Id))
                return new OperationResult().Failed("نسخه Global این Part Number از قبل وجود دارد.");

            part.MakeGlobal(_authHelper.CurrentAccountId());

            _partRepository.SaveChanges();

            _dispatcher.DispatchEvents(part.DomainEvents);
            part.ClearDomainEvents();

            return new OperationResult().Succeeded("قطعه به حالت سراسری تغییر یافت");
        }

        public OperationResult AddManufacturer(AddPartManufacturerCommand command)
        {
            var part = _partRepository.Get(command.PartId);
            if (part == null)
                return new OperationResult().Failed("قطعه یافت نشد");

            part.AddManufacturer(command.ManufacturerId, command.IsPrimary, command.Note);

            _partRepository.SaveChanges();

            _dispatcher.DispatchEvents(part.DomainEvents);
            part.ClearDomainEvents();

            return new OperationResult().Succeeded();
        }

        public OperationResult AddChild(AddPartChildCommand command)
        {
            var part = _partRepository.Get(command.ParentPartId);
            if (part == null)
                return new OperationResult().Failed("قطعه والد یافت نشد");

            part.AddChild(command.ChildPartId, command.Quantity, command.Level, command.RelationType);

            _partRepository.SaveChanges();

            _dispatcher.DispatchEvents(part.DomainEvents);
            part.ClearDomainEvents();

            return new OperationResult().Succeeded();
        }

        public OperationResult AddOrganization(AddPartOrganizationCommand command)
        {
            var part = _partRepository.Get(command.PartId);
            if (part == null)
                return new OperationResult().Failed("قطعه یافت نشد");

            part.AddOrganizationPermission(
                command.OrganizationId,
                command.IsOwner,
                command.CanUse,
                command.CanPurchase,
                command.CanSell,
                command.CanRepair,
                command.CanLease,
                command.CanShip,
                command.Note);

            _partRepository.SaveChanges();

            _dispatcher.DispatchEvents(part.DomainEvents);
            part.ClearDomainEvents();

            return new OperationResult().Succeeded();
        }

        public OperationResult SetApplicabilities(SetPartApplicabilitiesCommand command)
        {
            var part = _partRepository.GetWithDetails(command.PartId); // Include Applicabilities
            if (part == null) return new OperationResult().Failed("پارت یافت نشد.");

            part.ClearApplicabilities();

            foreach (var i in command.Items ?? new())
            {
                PartApplicability? a = i.Level switch
                {
                    PartApplicabilityLevel.AircraftType when i.AircraftTypeId.HasValue
                        => PartApplicability.ForType(part.Id, i.AircraftTypeId.Value),

                    PartApplicabilityLevel.AircraftModel when i.AircraftModelId.HasValue
                        => PartApplicability.ForModel(part.Id, i.AircraftModelId.Value),

                    PartApplicabilityLevel.AircraftRegister when i.AircraftRegisterId.HasValue
                        => PartApplicability.ForRegister(part.Id, i.AircraftRegisterId.Value),

                    _ => null
                };

                if (a != null)
                    part.AddApplicability(a);
            }

            _partRepository.SaveChanges();
            return new OperationResult().Succeeded();
        }

        public List<PartApplicabilityItemDto> GetApplicabilities(long partId)
        {
            var part = _partRepository.GetWithDetails(partId); // Include Applicabilities
            if (part == null) return new List<PartApplicabilityItemDto>();

            return part.Applicabilities.Select(x => new PartApplicabilityItemDto
            {
                Level = x.Level,
                AircraftTypeId = x.AircraftTypeId,
                AircraftModelId = x.AircraftModelId,
                AircraftRegisterId = x.AircraftRegisterId
            }).ToList();
        }

        public OperationResult Deactivate(DeactivatePartCommand command)
        {
            var result = new OperationResult();
            var part = _partRepository.Get(command.Id);
            if (part == null)
                return result.Failed("قطعه یافت نشد");

            if (!CanManageActivation(part))
                return result.Failed("دسترسی غیرمجاز.");

            part.Deactivate(_authHelper.CurrentAccountId());
            _partRepository.SaveChanges();

            _dispatcher.DispatchEvents(part.DomainEvents);
            part.ClearDomainEvents();

            return result.Succeeded("قطعه غیرفعال شد");
        }

        public OperationResult Activate(ActivatePartCommand command)
        {
            var result = new OperationResult();
            var part = _partRepository.Get(command.Id);
            if (part == null)
                return result.Failed("قطعه یافت نشد");

            if (!CanManageActivation(part))
                return result.Failed("دسترسی غیرمجاز.");

            part.Activate(_authHelper.CurrentAccountId());
            _partRepository.SaveChanges();

            _dispatcher.DispatchEvents(part.DomainEvents);
            part.ClearDomainEvents();

            return result.Succeeded("قطعه غیرفعال شد");
        }

        private bool CanManageActivation(Domain.PartAgg.Part part)
        {
            // ادمین کل: همه
            if (_authHelper.CurrentAccountIsAdmin())
                return true;

            // ادمین/کاربر سازمان: فقط غیرGlobal و متعلق به سازمان خودش
            if (!_authHelper.CurrentAccountIsOrganizationAdmin())
                return false;

            if (part.IsGlobal)
                return false;

            var orgId = _authHelper.CurrentAccountOrganizationId();
            return orgId.HasValue && part.OwnerOrganizationId == orgId;
        }

        // ==================== Queries ====================

        public PartDto GetById(long id)
        {
            var part = _partRepository.Get(id);
            if (part == null)
                return null;

            return MapToDto(part);
        }

        public PartDto GetByPartNumber(string partNumber)
        {
            var part = _partRepository.GetByPartNumber(partNumber);
            if (part == null)
                return null;

            return MapToDto(part);
        }

        public List<PartDto> Search(SearchPartsQuery query)
        {
            query ??= new SearchPartsQuery();

            var isAdmin = _authHelper.CurrentAccountIsAdmin();
            var accountOrgId = _authHelper.CurrentAccountOrganizationId();

            // غیر ادمین: همیشه سازمان خودش (پارامتر UI نادیده گرفته می‌شود)
            long? scopeOrgId = isAdmin
                ? query.OrganizationId
                : accountOrgId;

            var canFilterInactive =
                _authHelper.CurrentAccountIsAdmin() ||
                _authHelper.CurrentAccountIsOrganizationAdmin();

            if (!canFilterInactive)
                query.OnlyInactive = false;

            var parts = _partRepository.Search(
                query.PartNumber,
                query.Description,
                query.Keyword,
                isAdmin,
                scopeOrgId,
                query.OnlyInactive,
                page: query.Page < 1 ? 1 : query.Page,
                pageSize: query.PageSize < 1 ? 25 : query.PageSize);

            return parts.Select(MapToDto).ToList();
        }

        // ==================== Private Mapper ====================

        private PartDto MapToDto(Domain.PartAgg.Part part)
        {
            return new PartDto
            {
                Id = part.Id,
                PartNumber = part.PartNumber,
                Revision = part.Revision,
                Description = part.Description,
                Keyword = part.Keyword,
                Specification = part.Specification,
                ControlType = part.ControlType.ToString(),
                IsGlobal = part.IsGlobal,
                OwnerOrganizationId = part.OwnerOrganizationId,
                Note = part.Note,
                PartTypeId = part.PartTypeId,
                EquipmentTypeId = part.EquipmentTypeId,
                ClassificationId = part.ClassificationId,
                PurchaseUnitId = part.PurchaseUnitId,
                StorageUnitId = part.StorageUnitId,
                StockPolicyId = part.StockPolicyId,
                FloatQuantity = part.FloatQuantity,
                AveragePrice = part.AveragePrice,
                IsActive = part.IsActive,

                // فاز ۱
                AtaChapterId = part.AtaChapterId,
                WeightKg = part.WeightKg,
                VolumeM3 = part.VolumeM3,
                LengthCm = part.LengthCm,
                WidthCm = part.WidthCm,
                HeightCm = part.HeightCm,
                PreferredEnvironment = part.PreferredEnvironment,
                IsHazardous = part.IsHazardous,
                IsEsdSensitive = part.IsEsdSensitive,
                HasShelfLife = part.HasShelfLife
            };
        }
    }
}