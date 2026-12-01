using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.InventoryAgg.TransferAgg;

namespace PartManagement.Infrastructure.EFCore.Mapping.Inventory
{
    public class StockTransferMapping : IEntityTypeConfiguration<StockTransfer>
    {
        public void Configure(EntityTypeBuilder<StockTransfer> builder)
        {
            builder.ToTable("StockTransfers");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Number).HasMaxLength(64).IsRequired();
            builder.Property(x => x.Note).HasMaxLength(1024);
            builder.Property(x => x.Status).IsRequired();
            builder.Property(x => x.OrganizationId).IsRequired();
            builder.Property(x => x.FromStoreId).IsRequired();
            builder.Property(x => x.ToStoreId).IsRequired();

            builder.HasIndex(x => x.Number);
            builder.HasIndex(x => new { x.FromStoreId, x.Status });
            builder.HasIndex(x => new { x.ToStoreId, x.Status });

            builder.HasMany(x => x.Lines)
                .WithOne()
                .HasForeignKey(x => x.TransferId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(x => x.Lines)
                .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasField("_lines");
        }
    }
}