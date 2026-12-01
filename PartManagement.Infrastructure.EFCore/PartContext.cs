using Microsoft.EntityFrameworkCore;
using PartManagement.Domain.Basic_data.EquipmentTypeAgg;
using PartManagement.Domain.InventoryAgg.InventoryItemAgg;
using PartManagement.Domain.InventoryAgg.PutawayAgg;
using PartManagement.Domain.InventoryAgg.ReceiptAgg;
using PartManagement.Domain.InventoryAgg.ReceivingInspectionAgg;
using PartManagement.Domain.InventoryAgg.StockMovementAgg;
using PartManagement.Domain.InventoryAgg.TransferAgg;
using PartManagement.Domain.PartAgg;
using PartManagement.Domain.Stock.StockTypeAgg;
using PartManagement.Domain.Stock.StoreAgg;
using PartManagement.Domain.StockAgg.StoreAgg;
using PartManagement.Infrastructure.EFCore.Mapping;

namespace PartManagement.Infrastructure.EFCore
{
    public class PartContext : DbContext
    {
        public DbSet<StockType> StockTypes { get; set; }
        public DbSet<EquipmentType> EquipmentTypes { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<StoreStockType> StoreStockTypes { get; set; }
        public DbSet<Part> Parts { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
        public DbSet<PartAlternate> PartAlternates { get; set; }
        public DbSet<StoreZone> StoreZones { get; set; }
        public DbSet<ReceivingInspectionItem> ReceivingInspectionItems { get; set; }
        public DbSet<ReceivingInspectionResult> ReceivingInspectionResults { get; set; }
        public DbSet<ReceivingInspectionCheck> ReceivingInspectionChecks { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<ReceiptLine> ReceiptLines { get; set; }
        public DbSet<Putaway> Putaways { get; set; }
        public DbSet<PutawayLine> PutawayLines { get; set; }
        public DbSet<StockTransfer> StockTransfers { get; set; }
        public DbSet<StockTransferLine> StockTransferLines { get; set; }


        public PartContext(DbContextOptions<PartContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var assembly = typeof(PartAlternateMapping).Assembly;
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
