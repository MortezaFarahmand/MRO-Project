using _0_Framework.Application;
using _01_MROQuery.Contracts.ATAChapter;
using _01_MROQuery.Contracts.Organization;
using FleetManagement.Application.Contracts.AircraftModel;
using FleetManagement.Application.Contracts.AircraftModel.DTOs;
using FleetManagement.Application.Contracts.AircraftModel.Queries;
using FleetManagement.Application.Contracts.AircraftType;
using FleetManagement.Application.Contracts.AircraftType.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using PartManagement.Application.Contracts.Part;
using PartManagement.Application.Contracts.Part.Commands;
using PartManagement.Application.Contracts.Part.DTOs;
using PartManagement.Application.Contracts.Part.Queries;
using PartManagement.Application.Contracts.Stock.StockType;
using PartManagement.Application.Contracts.Stock.Store;
using PartManagement.Domain.PartAgg.Enum;
using PartManagement.Domain.StockAgg.StoreAgg.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
// usingهای مربوط به Organization / PartType / Unit در صورت وجود در پروژه‌ات

namespace ServiceHost.Areas.Administration.Pages.Part.Parts
{
    public class IndexModel : PageModel
    {
        [TempData]
        public string Message { get; set; }

        [BindProperty(SupportsGet = true)]
        public SearchPartsQuery SearchModel { get; set; } = new();
        public List<PartDto> Parts { get; set; } = new();
        public SelectList Organizations { get; set; }
        public SelectList StockTypes { get; set; }
        public List<StoreViewModel> Stores { get; set; } = new();
        public bool IsSystemAdmin { get; set; }
        public long? CurrentOrganizationId { get; set; }
        public bool CanFilterInactive { get; set; }
        public bool IsOrganizationAdmin { get; set; }

        private readonly IPartApplication _partApplication;
        private readonly IAtaChapterQuery _ataChapterQuery;
        private readonly IStockTypeApplication _stockTypeApplication;
        private readonly IStoreApplication _storeApplication;
        // در صورت داشتن این سرویس‌ها از آن‌ها استفاده کن؛ وگرنه SelectList خالی بگذار
        private readonly IOrganizationQuery _organizationQuery;
        private readonly IAircraftTypeApplication _aircraftTypeApplication;
        private readonly IAircraftModelApplication _aircraftModelApplication;
        //private readonly IPartTypeApplication _partTypeApplication;
        // ...
        private readonly IAuthHelper _authHelper;

        public IndexModel(
            IPartApplication partApplication,
            IAtaChapterQuery ataChapterQuery,
            IOrganizationQuery organizationQuery,
            IAuthHelper authHelper,
            IStockTypeApplication stockTypeApplication,
            IStoreApplication storeApplication,
            IAircraftTypeApplication aircraftTypeApplication,
            IAircraftModelApplication aircraftModelApplication)
        {
            _partApplication = partApplication;
            _ataChapterQuery = ataChapterQuery;
            _organizationQuery = organizationQuery;
            _authHelper = authHelper;
            _stockTypeApplication = stockTypeApplication;
            _storeApplication = storeApplication;
            _aircraftTypeApplication = aircraftTypeApplication;
            _aircraftModelApplication = aircraftModelApplication;
        }

            public void OnGet()
        {
            IsSystemAdmin = _authHelper.CurrentAccountIsAdmin();
            IsOrganizationAdmin = _authHelper.CurrentAccountIsOrganizationAdmin();
            CurrentOrganizationId = _authHelper.CurrentAccountOrganizationId();
            SearchModel.IsAdmin = IsSystemAdmin;
            CanFilterInactive = IsSystemAdmin || IsOrganizationAdmin;

            // کاربر عادی هرگز IncludeInactive نفرستد
            if (!CanFilterInactive)
                SearchModel.OnlyInactive = false;

            // ترجیحاً لیست مجاز، نه همه:
            var orgs = _organizationQuery.GetAllowedOrganizations(CurrentOrganizationId ?? 0);
            //var orgs = _organizationApplication.GetOrganizations(); // موقتاً
            Organizations = new SelectList(orgs, "Id", "NameEn", SearchModel.OrganizationId);

            StockTypes = new SelectList(
                _stockTypeApplication.GetStockTypesBy(SearchModel.OrganizationId),
                "Id", "Name");

            Parts = _partApplication.Search(SearchModel) ?? new();
        }

        public IActionResult OnGetCreate()
        {
            var command = new CreatePartCommand();
            FillCreateLookups(command);
            return Partial("./Create", command);
        }

        public JsonResult OnPostCreate(CreatePartCommand command)
        {
            var result = _partApplication.Create(command);
            return new JsonResult(result);
        }

        public IActionResult OnGetCloneForMyOrganization(long id)
        {
            var result = _partApplication.CloneGlobalForOrganization(id);
            Message = result.Message;
            return RedirectToPage("./Index");
        }

        public IActionResult OnGetEdit(long id)
        {
            var part = _partApplication.GetById(id);
            if (part == null)
                return NotFound();

            var command = new EditPartCommand
            {
                Id = part.Id,
                PartNumber = part.PartNumber,
                Description = part.Description,
                Keyword = part.Keyword,
                Specification = part.Specification,
                Note = part.Note,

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

            command.IsSystemAdmin = _authHelper.CurrentAccountIsAdmin();

            FillEditLookups(command);
            return Partial("./Edit", command);
        }

        public JsonResult OnPostEdit(EditPartCommand command)
        {
            var result = _partApplication.Edit(command);
            return new JsonResult(result);
        }

        public IActionResult OnGetMakeGlobal(long id)
        {
            if (!_authHelper.CurrentAccountIsAdmin())
            {
                Message = "فقط ادمین سیستم می‌تواند قطعه را Global کند.";
                return RedirectToPage("./Index");
            }

            var result = _partApplication.MakeGlobal(new MakePartGlobalCommand { Id = id });
            Message = result.Message;
            return RedirectToPage("./Index");
        }

        public IActionResult OnGetSearchParts(string term)
        {
            var model = new SearchPartsQuery
            {
                PartNumber = string.IsNullOrWhiteSpace(term) ? null : term.Trim()
            };

            var parts = (_partApplication.Search(model) ?? new List<PartDto>())
                .Take(40)
                .Select(x => new
                {
                    id = x.Id,
                    text = x.PartNumber + (string.IsNullOrWhiteSpace(x.Description) ? "" : " | " + x.Description)
                });

            return new JsonResult(parts);
        }

        public IActionResult OnGetApplicabilities(long id)
        {
            var part = _partApplication.GetById(id);
            if (part == null)
                return NotFound();

            var types = _aircraftTypeApplication.GetAllActive()
                        ?? new List<AircraftTypeDto>();

            // همه مدل‌ها (فعال) — اگر Search با IsActive=true کافی است
            var models = _aircraftModelApplication.Search(new SearchAircraftModelQuery
            {
                IsActive = true
            }) ?? new List<AircraftModelDto>();

            var existing = _partApplication.GetApplicabilities(id) ?? new List<PartApplicabilityItemDto>();

            var model = new PartApplicabilitiesViewModel
            {
                PartId = part.Id,
                PartNumber = part.PartNumber,
                Description = part.Description,
                Items = existing,
                
                AircraftTypes = new SelectList(
                    types.Select(x => new { x.Id, Name = $"{x.Code} - {x.Name}" }),
                    "Id", "Name"),

                AircraftModels = new SelectList(
                    models.Select(x => new { x.Id, Name = $"{x.Code} - {x.Name}" }),
                    "Id", "Name"),

                // Register هنوز اپلیکیشن نداری
                AircraftRegisters = new SelectList(
                    Enumerable.Empty<object>(), "Id", "Display")
            };

            return Partial("./Applicabilities", model);
        }

        public JsonResult OnPostSetApplicabilities(SetPartApplicabilitiesCommand command)
        {
            var result = _partApplication.SetApplicabilities(command);
            return new JsonResult(result);
        }

        public IActionResult OnGetDeactivate(long id)
        {
            var result = _partApplication.Deactivate(new DeactivatePartCommand { Id = id });
            Message = result.Message;
            return RedirectToPage("./Index");
        }

        public IActionResult OnGetActivate(long id)
        {
            var result = _partApplication.Activate(new ActivatePartCommand { Id = id });
            Message = result.Message;
            return RedirectToPage("./Index");
        }

        // ----------------- Lookups -----------------

        private void FillCreateLookups(CreatePartCommand command)
        {
            command.ControlTypes = EnumSelect<PartControlType>();
            command.EnvironmentalClasses = EnumSelect<EnvironmentalClass>();
            command.AtaChapters = LoadAtaChapters();

            var isAdmin = _authHelper.CurrentAccountIsAdmin();
            var currentOrgId = _authHelper.CurrentAccountOrganizationId();

            var orgs = _organizationQuery.GetAllowedOrganizations(currentOrgId ?? 0);

            if (!isAdmin && currentOrgId.HasValue)
            {
                command.OwnerOrganizationId = currentOrgId;
                command.IsGlobal = false;
            }

            command.Organizations = new SelectList(
                orgs.Select(x => new
                {
                    x.Id,
                    Name = string.IsNullOrWhiteSpace(x.NameFa) ? x.NameEn : x.NameFa
                }),
                "Id",
                "Name",
                command.OwnerOrganizationId);

            command.IsOrganizationLocked = !isAdmin;

            command.PartTypes = EmptySelect();
            command.EquipmentTypes = EmptySelect();
            command.Classifications = EmptySelect();
            command.Units = EmptySelect();
            command.StockPolicies = EmptySelect();


            // هنوز ماژول/سرویس ندارند → خالی
            command.PartTypes = EmptySelect();
            command.EquipmentTypes = EmptySelect();
            command.Classifications = EmptySelect();
            command.Units = EmptySelect();
            command.StockPolicies = EmptySelect();
        }

        private void FillEditLookups(EditPartCommand command)
        {
            command.EnvironmentalClasses = EnumSelect<EnvironmentalClass>(command.PreferredEnvironment);
            command.AtaChapters = LoadAtaChapters(command.AtaChapterId);
        }

        private SelectList LoadAtaChapters(object selected = null)
        {
            var list = _ataChapterQuery.GetAll() ?? new();
            // اگر Display نداری از Name/Code استفاده کن
            return new SelectList(list, "Id", "Display", selected);
        }

        private static SelectList EnumSelect<T>(object selected = null) where T : struct, Enum
        {
            var items = Enum.GetValues(typeof(T)).Cast<T>()
                .Select(e => new { Id = Convert.ToInt32(e), Name = e.ToString() });
            return new SelectList(items, "Id", "Name", selected);
        }

        private static SelectList EmptySelect()
            => new SelectList(Enumerable.Empty<object>(), "Id", "Name");
    }
}