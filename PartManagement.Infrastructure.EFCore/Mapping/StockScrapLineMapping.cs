using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.InventoryAgg.ScrapAgg;

namespace PartManagement.Infrastructure.EFCore.Mapping.Inventory
{
    public class StockScrapLineMapping : IEntityTypeConfiguration<StockScrapLine>
    {
        public void Configure(EntityTypeBuilder<StockScrapLine> builder)
        {
            builder.ToTable("StockScrapLines");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.ScrapId).IsRequired();
            builder.Property(x => x.InventoryItemId).IsRequired();
            builder.Property(x => x.PartId).IsRequired();
            builder.Property(x => x.Quantity).HasColumnType("decimal(18,4)").IsRequired();
            builder.Property(x => x.SerialNumber).HasMaxLength(128).IsRequired();
            builder.Property(x => x.BatchNumber).HasMaxLength(128).IsRequired();

            builder.HasIndex(x => x.ScrapId);
            builder.HasIndex(x => x.InventoryItemId);
        }
    }
}