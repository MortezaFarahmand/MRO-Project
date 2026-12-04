using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.InventoryAgg.AdjustmentAgg;

namespace PartManagement.Infrastructure.EFCore.Mapping.Inventory
{
    public class StockAdjustmentLineMapping : IEntityTypeConfiguration<StockAdjustmentLine>
    {
        public void Configure(EntityTypeBuilder<StockAdjustmentLine> builder)
        {
            builder.ToTable("StockAdjustmentLines");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.AdjustmentId).IsRequired();
            builder.Property(x => x.InventoryItemId).IsRequired();
            builder.Property(x => x.PartId).IsRequired();
            builder.Property(x => x.QuantityBefore).HasColumnType("decimal(18,4)");
            builder.Property(x => x.QuantityAfter).HasColumnType("decimal(18,4)");
            builder.Property(x => x.QuantityDelta).HasColumnType("decimal(18,4)");
            builder.Property(x => x.SerialNumber).HasMaxLength(128).IsRequired(false);
            builder.Property(x => x.BatchNumber).HasMaxLength(128).IsRequired(false);

            builder.HasIndex(x => x.AdjustmentId);
            builder.HasIndex(x => x.InventoryItemId);
        }
    }
}