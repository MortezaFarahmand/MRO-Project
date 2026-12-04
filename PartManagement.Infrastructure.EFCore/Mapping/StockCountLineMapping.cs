using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.InventoryAgg.StockCountAgg;

namespace PartManagement.Infrastructure.EFCore.Mapping.Inventory
{
    public class StockCountLineMapping : IEntityTypeConfiguration<StockCountLine>
    {
        public void Configure(EntityTypeBuilder<StockCountLine> builder)
        {
            builder.ToTable("StockCountLines");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.StockCountId).IsRequired();
            builder.Property(x => x.InventoryItemId).IsRequired();
            builder.Property(x => x.PartId).IsRequired();
            builder.Property(x => x.PartNumber).HasMaxLength(64);
            builder.Property(x => x.QuantityBook).HasColumnType("decimal(18,4)");
            builder.Property(x => x.QuantityCounted1).HasColumnType("decimal(18,4)");
            builder.Property(x => x.QuantityCounted2).HasColumnType("decimal(18,4)");
            builder.Property(x => x.QuantityCounted3).HasColumnType("decimal(18,4)");
            builder.Property(x => x.FinalCounted).HasColumnType("decimal(18,4)");
            builder.Property(x => x.SerialNumber).HasMaxLength(128);
            builder.Property(x => x.BatchNumber).HasMaxLength(128);

            builder.HasIndex(x => x.StockCountId);
            builder.HasIndex(x => x.InventoryItemId);
        }
    }
}