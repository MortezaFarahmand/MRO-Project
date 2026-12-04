using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.InventoryAgg.AllocationAgg;

namespace PartManagement.Infrastructure.EFCore.Mapping.Inventory
{
    public class StockAllocationMapping : IEntityTypeConfiguration<StockAllocation>
    {
        public void Configure(EntityTypeBuilder<StockAllocation> builder)
        {
            builder.ToTable("StockAllocations");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Number).HasMaxLength(64).IsRequired();
            builder.Property(x => x.Note).HasMaxLength(1024);
            builder.Property(x => x.Status).IsRequired();
            builder.Property(x => x.OrganizationId).IsRequired();
            builder.Property(x => x.StoreId).IsRequired();

            builder.HasIndex(x => x.Number);
            builder.HasIndex(x => new { x.StoreId, x.Status });
            builder.HasIndex(x => x.WorkOrderId);

            builder.HasMany(x => x.Lines)
                .WithOne()
                .HasForeignKey(x => x.AllocationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(x => x.Lines)
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasField("_lines");
        }
    }
}