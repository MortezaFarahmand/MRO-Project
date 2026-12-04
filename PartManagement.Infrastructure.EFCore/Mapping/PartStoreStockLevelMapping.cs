using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.InventoryAgg.StockLevelAgg;

namespace PartManagement.Infrastructure.EFCore.Mapping
{
    public class PartStoreStockLevelMapping : IEntityTypeConfiguration<PartStoreStockLevel>
    {
        public void Configure(EntityTypeBuilder<PartStoreStockLevel> builder)
        {
            builder.ToTable("PartStoreStockLevels");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.OrganizationId).IsRequired();
            builder.Property(x => x.PartId).IsRequired();
            builder.Property(x => x.StoreId).IsRequired();
            builder.Property(x => x.MinQuantity).HasColumnType("decimal(18,4)");
            builder.Property(x => x.MaxQuantity).HasColumnType("decimal(18,4)");
            builder.Property(x => x.ReorderQuantity).HasColumnType("decimal(18,4)");
            builder.Property(x => x.IsActive).IsRequired();

            builder.HasIndex(x => new { x.PartId, x.StoreId }).IsUnique();
            builder.HasIndex(x => new { x.StoreId, x.IsActive });
        }
    }
}
