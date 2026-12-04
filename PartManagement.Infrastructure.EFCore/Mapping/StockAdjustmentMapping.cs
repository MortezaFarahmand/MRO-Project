using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.InventoryAgg.AdjustmentAgg;

namespace PartManagement.Infrastructure.EFCore.Mapping.Inventory
{
    public class StockAdjustmentMapping : IEntityTypeConfiguration<StockAdjustment>
    {
        public void Configure(EntityTypeBuilder<StockAdjustment> builder)
        {
            builder.ToTable("StockAdjustments");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Number).HasMaxLength(64).IsRequired();
            builder.Property(x => x.Note).HasMaxLength(1024).IsRequired(false);
            builder.Property(x => x.Status).IsRequired();
            builder.Property(x => x.Reason).IsRequired();
            builder.Property(x => x.OrganizationId).IsRequired();
            builder.Property(x => x.StoreId).IsRequired();

            builder.HasIndex(x => x.Number);
            builder.HasIndex(x => new { x.StoreId, x.Status });

            builder.HasMany(x => x.Lines)
                .WithOne()
                .HasForeignKey(x => x.AdjustmentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(x => x.Lines)
                .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasField("_lines");
        }
    }
}
