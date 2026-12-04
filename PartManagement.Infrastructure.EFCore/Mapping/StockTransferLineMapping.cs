using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.InventoryAgg.TransferAgg;

namespace PartManagement.Infrastructure.EFCore.Mapping.Inventory
{
    public class StockTransferLineMapping : IEntityTypeConfiguration<StockTransferLine>
    {
        public void Configure(EntityTypeBuilder<StockTransferLine> builder)
        {
            builder.ToTable("StockTransferLines");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TransferId).IsRequired();
            builder.Property(x => x.InventoryItemId).IsRequired();
            builder.Property(x => x.PartId).IsRequired();
            builder.Property(x => x.Quantity).HasColumnType("decimal(18,4)");
            builder.Property(x => x.SerialNumber).HasMaxLength(128).IsRequired(false);
            builder.Property(x => x.BatchNumber).HasMaxLength(128).IsRequired(false);

            builder.HasIndex(x => x.TransferId);
            builder.HasIndex(x => x.InventoryItemId);
        }
    }
}