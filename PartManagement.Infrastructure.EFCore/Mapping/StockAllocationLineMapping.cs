using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.InventoryAgg.AllocationAgg;

namespace PartManagement.Infrastructure.EFCore.Mapping.Inventory
{
    public class StockAllocationLineMapping : IEntityTypeConfiguration<StockAllocationLine>
    {
        public void Configure(EntityTypeBuilder<StockAllocationLine> builder)
        {
            builder.ToTable("StockAllocationLines");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.AllocationId).IsRequired();
            builder.Property(x => x.InventoryItemId).IsRequired();
            builder.Property(x => x.PartId).IsRequired();
            builder.Property(x => x.Quantity).HasColumnType("decimal(18,4)").IsRequired();
            builder.Property(x => x.SerialNumber).HasMaxLength(128).IsRequired();
            builder.Property(x => x.BatchNumber).HasMaxLength(128).IsRequired();

            builder.HasIndex(x => x.AllocationId);
            builder.HasIndex(x => x.InventoryItemId);
        }
    }
}