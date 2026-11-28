using _0_Framework.Application;
using _01_MROQuery.Contracts.City;
using _01_MROQuery.Contracts.Station;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using OrganizationManagement.Application.Contracts.Organization;
using OrganizationManagement.Configuration.Permissions;
using PartManagement.Application.Contracts.Stock.Commands;
using PartManagement.Application.Contracts.Stock.DTOs;
using PartManagement.Application.Contracts.Stock.Putaway;
using PartManagement.Application.Contracts.Stock.StockType;
using PartManagement.Application.Contracts.Stock.Store;
using PartManagement.Application.Contracts.Stock.StoreZone;
using PartManagement.Application.Stock.Services;
using PartManagement.Configuration.Permissions;
using PartManagement.Domain.StockAgg.StoreAgg.Enum;
using System.Collections.Generic;
using System.Linq;

namespace ServiceHost.Areas.Administration.Pages.Part.Stock.Stores
{
    //[Authorize(Roles = "1, 3")]
    public class IndexModel : PageModel
    {
        [TempData]
        public string Message { get; set; }

        [BindProperty(SupportsGet = true)]
        public StoreSearchModel SearchModel { get; set; } = new();

        public List<StoreViewModel> Stores { get; set; }
        public SelectList StockTypes { get; set; }
        public SelectList Organizations { get; set; }
        public SelectList StoreParents { get; set; }
        //public SelectList Stations { get; set; }
        //public SelectList Cities { get; set; }

        private readonly IStoreApplication _storeApplication;
        private readonly IStockTypeApplication _stockTypeApplication;
        private readonly IOrganizationApplication _organizationApplication;
        private readonly IAuthHelper _authHelper;
        private readonly IStoreZoneApplication _storeZoneApplication;
        private readonly ICityQuery _cityQuery;
        private readonly IStationQuery _stationQuery;
        private readonly IPutawayService _putawayService;

        public IndexModel(
            IStoreApplication storeApplication,
            IStockTypeApplication stockTypeApplication,
            IOrganizationApplication organizationApplication,
            IAuthHelper authHelper,
            IStoreZoneApplication storeZoneApplication,
            ICityQuery cityQuery, IStationQuery stationQuery,
            IPutawayService putawayService)
        {
            _storeApplication = storeApplication;
            _stockTypeApplication = stockTypeApplication;
            _organizationApplication = organizationApplication;
            _authHelper = authHelper;
            _storeZoneApplication = storeZoneApplication;
            _cityQuery = cityQuery;
            _stationQuery = stationQuery;
            _putawayService = putawayService;
        }

        public void OnGet()
        {
            Organizations = new SelectList(_organizationApplication.GetOrganizations(), "Id", "NameEn");
            StockTypes = new SelectList(_stockTypeApplication.GetStockTypesBy(SearchModel.OrganizationId), "Id", "Name");

            //Stations = new SelectList(_stationQuery.GetAll(), "Id", "Display");
            Stores = _storeApplication.Search(SearchModel);
        }

        public IActionResult OnGetCreate()
        {
            var organizations = _organizationApplication.GetOrganizations()
                .Select(o => new OrganizationSimpleDto { Id = o.Id, NameEn = o.NameEn }).ToList();
            var cities = _cityQuery.GetAll().Select(c => new CitySimpleDto { Id = c.Id, Display = c.Display }).ToList();
            //var stations = _stationQuery.GetAll().Select(c => new StationSimpleDto { Id = c.Id, Display = c.Display }).ToList();
            var parentStores = _storeApplication.GetStoresForParent(_authHelper.CurrentAccountOrganizationId());


            var command = new CreateStore
            {
                OrganizationId = _authHelper.CurrentAccountOrganizationId(),
                Organizations = organizations,
                IsAdmin = _authHelper.CurrentAccountIsAdmin(),
                StockTypeIds = new List<long>(),
                StockTypes = new List<StockTypeViewModel>(),
                Cities = cities,
                //Stations = stations
                ParentStores = parentStores
            };

            if (command.OrganizationId.HasValue)
            {
                command.StockTypes =
                    _stockTypeApplication.GetStockTypesBy(command.OrganizationId)
                    ?? new List<StockTypeViewModel>();
            }


            return Partial("./Create", command);
        }

        public JsonResult OnPostCreate(CreateStore command)
        {
            var result = _storeApplication.Create(command);
            return new JsonResult(result);
        }

        public IActionResult OnGetEdit(long id)
        {
            var store = _storeApplication.GetDetails(id);
            if (store == null)
                return NotFound();

            long? organizationId = store.OrganizationId
                                   ?? _authHelper.CurrentAccountOrganizationId();

            store.StockTypes = _stockTypeApplication.GetStockTypesBy(organizationId)
                               ?? new List<StockTypeViewModel>();

            var organizations = _organizationApplication.GetOrganizations()
                                ?? new List<OrganizationViewModel>();

            store.Organizations = organizations
                .Select(o => new OrganizationSimpleDto { Id = o.Id, NameEn = o.NameEn })
                .ToList();

            // شهرها
            store.Cities = _cityQuery.GetAll()
                .Select(c => new CitySimpleDto { Id = c.Id, Display = c.Display })
                .ToList();

            // نمایش ایستگاه فعلی (برای tom-select-ajax)
            if (store.StationId > 0)
            {
                var station = _stationQuery.GetById(store.StationId);
                store.StationDisplay = station?.Display;
            }

            store.ParentStores = _storeApplication.GetStoresForParent(
                                store.OrganizationId, excludeStoreId: store.Id);   // خودش را حذف می‌کنیم

            store.IsAdmin = _authHelper.CurrentAccountIsAdmin();

            return Partial("./Edit", store);
        }

        public JsonResult OnPostEdit(EditStore command)
        {
            var result = _storeApplication.Edit(command);
            return new JsonResult(result);
        }

        public IActionResult OnGetStockTypes(long organizationId)
        {
            var isAdmin = _authHelper.CurrentAccountIsAdmin();
            var accountOrganizationId = _authHelper.CurrentAccountOrganizationId();

            if (!isAdmin && organizationId != accountOrganizationId)
                return Forbid();

            var stockTypes = _stockTypeApplication.GetStockTypesBy(organizationId);
            return new JsonResult(stockTypes.Select(x => new StockTypeViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Code = x.Code
            }));
        }

        public IActionResult OnGetDeactive(long id)
        {
            var result = _storeApplication.Deactivate(id);
            Message = result.Message;
            return RedirectToPage("./Index");
        }

        public IActionResult OnGetIsActive(long id)
        {
            var result = _storeApplication.Activate(id);
            Message = result.Message;
            return RedirectToPage("./Index");
        }


        // ==================== Policies (مودال) ====================

        public IActionResult OnGetPolicies(long id)
        {
            var store = _storeApplication.GetDetails(id);
            if (store == null)
                return NotFound();

            var receiving = new UpdateStoreReceivingPolicyCommand
            {
                StoreId = id,
                InspectionMode = store.ReceivingInspectionMode,
                InspectionDeadlineHours = store.InspectionDeadlineHours,
                AllowOneStepReceiveAndInspect = store.AllowOneStepReceiveAndInspect,
                DefaultReceivingHoldZoneId = store.DefaultReceivingHoldZoneId,
                PutawayAfterReceipt = store.PutawayAfterReceipt
            };

            var placement = new UpdateStorePlacementPolicyCommand
            {
                StoreId = id,
                Criteria = store.PlacementCriteria != null && store.PlacementCriteria.Any()
                    ? store.PlacementCriteria
                    : DefaultPlacementCriteria()
            };

            var zones = (_storeZoneApplication.GetByStore(id) ?? new List<StoreZoneDto>())
                .Where(z => z.IsActive &&
                            (z.ZoneType == ZoneType.ReceivingHold || z.ZoneType == ZoneType.Quarantine))
                .ToList();

            return Partial("./Policies", new StorePoliciesViewModel
            {
                StoreId = id,
                StoreName = store.Name,
                Receiving = receiving,
                Placement = placement,
                HoldZones = zones
            });
        }

        private static List<PlacementCriterionDto> DefaultPlacementCriteria()
        {
            return new List<PlacementCriterionDto>
                {
            new() { Type = CriterionType.HazardClass, Enforcement = CriterionEnforcement.Off, Priority = 1 },
            new() { Type = CriterionType.EsdSensitive, Enforcement = CriterionEnforcement.Off, Priority = 2 },
            new() { Type = CriterionType.ShelfLife, Enforcement = CriterionEnforcement.Off, Priority = 3 },
            new() { Type = CriterionType.EnvironmentalClass, Enforcement = CriterionEnforcement.Off, Priority = 4 },
            new() { Type = CriterionType.StockType, Enforcement = CriterionEnforcement.Off, Priority = 5 },
            new() { Type = CriterionType.LocationKind, Enforcement = CriterionEnforcement.Off, Priority = 6 },
            new() { Type = CriterionType.PartPhysical, Enforcement = CriterionEnforcement.Off, Priority = 7 },
            new() { Type = CriterionType.AircraftModel, Enforcement = CriterionEnforcement.Off, Priority = 8 },
            new() { Type = CriterionType.AtaChapter, Enforcement = CriterionEnforcement.Off, Priority = 9 },
            new() { Type = CriterionType.KeywordGroup, Enforcement = CriterionEnforcement.Off, Priority = 10 },
                };
        }

        public IActionResult OnPostReceivingPolicy(UpdateStoreReceivingPolicyCommand command)
        {
            var result = _storeApplication.UpdateReceivingPolicy(command);
            return new JsonResult(result);
        }

        public IActionResult OnPostPlacementPolicy(UpdateStorePlacementPolicyCommand command)
        {
            var result = _storeApplication.UpdatePlacementPolicy(command);
            return new JsonResult(result);
        }



        /// <summary>
        /// تست دستی Putaway:
        /// /Administration/Part/Stock/Stores?handler=SuggestPutaway&amp;storeId=1&amp;isHazardous=false&amp;isEsd=true
        /// </summary>
        public IActionResult OnGetSuggestPutaway(
            long storeId,
            long? ataChapterId = null,
            long? aircraftModelId = null,
            string keywordGroup = null,
            long? stockTypeId = null,
            bool isHazardous = false,
            bool isEsd = false,
            bool hasShelfLife = false,
            decimal? weightKg = null,
            decimal? volumeM3 = null)
        {
            var request = new PutawayRequestDto
            {
                StoreId = storeId,
                AtaChapterId = ataChapterId,
                AircraftModelId = aircraftModelId,
                KeywordGroup = keywordGroup,
                StockTypeId = stockTypeId,
                IsHazardous = isHazardous,
                IsEsdSensitive = isEsd,
                HasShelfLife = hasShelfLife,
                WeightKg = weightKg,
                VolumeM3 = volumeM3
            };

            var result = _putawayService.Suggest(request);
            return new JsonResult(result);
        }
    }

    public class StorePoliciesViewModel
    {
        public long StoreId { get; set; }
        public string StoreName { get; set; }
        public UpdateStoreReceivingPolicyCommand Receiving { get; set; }
        public UpdateStorePlacementPolicyCommand Placement { get; set; }
        public List<StoreZoneDto> HoldZones { get; set; } = new();
    }


}
