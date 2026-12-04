using _0_Framework.Application;
using _0_Framework.Domain;
using _0_Framework.Infrastructure;
using _01_MROQuery.Contracts.AircraftModel;
using _01_MROQuery.Contracts.ATAChapter;
using _01_MROQuery.Contracts.City;
using _01_MROQuery.Contracts.Organization;
using _01_MROQuery.Contracts.Station;
using _01_MROQuery.Query;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PartManagement.Application;
using PartManagement.Application.Basic_data;
using PartManagement.Application.Contracts.Basic_data.EquipmentType;
using PartManagement.Application.Contracts.Inventory.Adjustment;
using PartManagement.Application.Contracts.Inventory.Allocation;
using PartManagement.Application.Contracts.Inventory.InventoryItem;
using PartManagement.Application.Contracts.Inventory.InventoryItem.Queries;
using PartManagement.Application.Contracts.Inventory.Issue;
using PartManagement.Application.Contracts.Inventory.IssueRequest;
using PartManagement.Application.Contracts.Inventory.Putaway;
using PartManagement.Application.Contracts.Inventory.Receipt;
using PartManagement.Application.Contracts.Inventory.ReceivingInspection;
using PartManagement.Application.Contracts.Inventory.Return;
using PartManagement.Application.Contracts.Inventory.Scrap;
using PartManagement.Application.Contracts.Inventory.StockCount;
using PartManagement.Application.Contracts.Inventory.StockLevel;
using PartManagement.Application.Contracts.Inventory.StockLevel.Queries;
using PartManagement.Application.Contracts.Inventory.StockMovement;
using PartManagement.Application.Contracts.Inventory.StockMovement.Queries;
using PartManagement.Application.Contracts.Inventory.Transfer;
using PartManagement.Application.Contracts.Part;
using PartManagement.Application.Contracts.Stock.Putaway;
using PartManagement.Application.Contracts.Stock.StockType;
using PartManagement.Application.Contracts.Stock.Store;
using PartManagement.Application.Contracts.Stock.StoreZone;
using PartManagement.Application.Inventory;
using PartManagement.Application.Inventory.Services;
using PartManagement.Application.Part;
using PartManagement.Application.Stock;
using PartManagement.Application.Stock.Services;
using PartManagement.Application.StockApplications;
using PartManagement.Configuration.Permissions;
using PartManagement.Domain.Basic_data.EquipmentTypeAgg;
using PartManagement.Domain.InventoryAgg.AdjustmentAgg;
using PartManagement.Domain.InventoryAgg.AllocationAgg;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.InventoryAgg.IssueRequestAgg;
using PartManagement.Domain.InventoryAgg.PutawayAgg;
using PartManagement.Domain.InventoryAgg.ReceiptAgg;
using PartManagement.Domain.InventoryAgg.ReceivingInspectionAgg;
using PartManagement.Domain.InventoryAgg.ScrapAgg;
using PartManagement.Domain.InventoryAgg.StockCountAgg;
using PartManagement.Domain.InventoryAgg.StockLevelAgg;
using PartManagement.Domain.InventoryAgg.StockMovementAgg;
using PartManagement.Domain.InventoryAgg.TransferAgg;
using PartManagement.Domain.PartAgg;
using PartManagement.Domain.Stock.StockTypeAgg;
using PartManagement.Domain.Stock.StoreAgg;
using PartManagement.Domain.StockAgg.StoreAgg;
using PartManagement.Infrastructure.EFCore;
using PartManagement.Infrastructure.EFCore.Repository;
using PartManagement.Infrastructure.EFCore.Repository.Basic_data;
using PartManagement.Infrastructure.EFCore.Repository.Inventory;
using PartManagement.Infrastructure.EFCore.Repository.Stock;

namespace PartManagement.Configuration
{
    public class PartManagementBootstrapper
    {
        public static void Configure(IServiceCollection services, string connectionString)
        {
            services.AddTransient<IStockTypeApplication, StockTypeApplication>();
            services.AddTransient<IStockTypeRepository, StockTypeRepository>();

            services.AddTransient<IEquipmentTypeApplication, EquipmentTypeApplication>();
            services.AddTransient<IEquipmentTypeRepository, EquipmentTypeRepository>();

            services.AddTransient<IStoreApplication, StoreApplication>();
            services.AddTransient<IStoreRepository, StoreRepository>();

            services.AddTransient<IPartApplication, PartApplication>();
            services.AddTransient<IPartRepository, PartRepository>();

            services.AddTransient<IInventoryItemApplication, InventoryItemApplication>();
            services.AddTransient<IInventoryItemRepository, InventoryItemRepository>();

            services.AddTransient<IStockMovementApplication, StockMovementApplication>();
            services.AddTransient<IStockMovementRepository, StockMovementRepository>();

            services.AddTransient<IPartAlternateApplication, PartAlternateApplication>();
            services.AddTransient<IPartAlternateRepository, PartAlternateRepository>();

            services.AddTransient<IReceivingInspectionItemRepository, ReceivingInspectionItemRepository>();
            services.AddTransient<IReceivingInspectionResultRepository, ReceivingInspectionResultRepository>();
            services.AddTransient<IReceivingInspectionApplication, ReceivingInspectionApplication>();

            services.AddTransient<IStoreZoneRepository, StoreZoneRepository>();
            services.AddTransient<IStoreZoneApplication, StoreZoneApplication>();

            services.AddTransient<IReceiptRepository, ReceiptRepository>();
            services.AddTransient<IReceiptApplication, ReceiptApplication>();
            services.AddTransient<IReceiptPostInspectionService, ReceiptPostInspectionService>();

            services.AddTransient<IPutawayApplication, PutawayApplication>();
            services.AddTransient<IPutawayRepository, PutawayRepository>();
            services.AddTransient<IPutawayService, PutawayService>();

            services.AddTransient<IIssueApplication, IssueApplication>();
            services.AddTransient<IInventoryIssueGuard, InventoryIssueGuard>();

            services.AddTransient<IStockTransferRepository, StockTransferRepository>();
            services.AddTransient<IStockTransferApplication, StockTransferApplication>();

            services.AddTransient<IStockAdjustmentRepository, StockAdjustmentRepository>();
            services.AddTransient<IStockAdjustmentApplication, StockAdjustmentApplication>();

            services.AddTransient<IStockScrapRepository, StockScrapRepository>();
            services.AddTransient<IStockScrapApplication, StockScrapApplication>();

            services.AddTransient<IStockAllocationRepository, StockAllocationRepository>();
            services.AddTransient<IStockAllocationApplication, StockAllocationApplication>();

            services.AddTransient<IPartStoreStockLevelRepository, PartStoreStockLevelRepository>();
            services.AddTransient<IPartStoreStockLevelApplication, PartStoreStockLevelApplication>();
            services.AddTransient<IStockLevelQuery, StockLevelQuery>();

            services.AddTransient<IInventoryItemQuery, InventoryItemQuery>();
            services.AddTransient<IStockMovementQuery, StockMovementQuery>();

            services.AddTransient<IStockCountRepository, StockCountRepository>();
            services.AddTransient<IStockCountApplication, StockCountApplication>();

            services.AddTransient<IIssueRequestRepository, IssueRequestRepository>();
            services.AddTransient<IIssueRequestApplication, IssueRequestApplication>();

            services.AddTransient<IReturnToStockApplication, ReturnToStockApplication>();

            services.AddTransient<IOrganizationQuery, OrganizationQuery>();

            services.AddTransient<IAtaChapterQuery, AtaChapterQuery>();

            services.AddTransient<IAircraftModelQuery, AircraftModelQuery>();

            services.AddTransient<ICityQuery, CityQuery>();

            services.AddTransient<IStationQuery, StationQuery>();
                        
            services.AddTransient<IPermissionExposer, PartPermissionExposer>();

            services.AddTransient<IDomainEventDispatcher, NullDomainEventDispatcher>();


            services.AddDbContext<PartContext>(x => x.UseSqlServer(connectionString));
        }
    }
}

