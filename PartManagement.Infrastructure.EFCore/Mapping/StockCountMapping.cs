using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.InventoryAgg.StockCountAgg;

namespace PartManagement.Infrastructure.EFCore.Mapping
{
    public class StockCountMapping : IEntityTypeConfiguration<StockCount>
    {
        public void Configure(EntityTypeBuilder<StockCount> builder)
        {
            builder.ToTable("StockCounts");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Number).HasMaxLength(64).IsRequired();
            builder.Property(x => x.Note).HasMaxLength(1024);
            builder.Property(x => x.Status).IsRequired();
            builder.Property(x => x.OrganizationId).IsRequired();
            builder.Property(x => x.StoreId).IsRequired();
            builder.Property(x => x.CurrentStage).IsRequired();
            builder.Property(x => x.MaxStages).IsRequired();
            builder.Property(x => x.HasOverride).IsRequired();
            builder.Property(x => x.OverrideNote).HasMaxLength(512).IsRequired(false);

            builder.HasIndex(x => x.Number);
            builder.HasIndex(x => new { x.StoreId, x.Status });

            builder.HasMany(x => x.Lines)
                .WithOne()
                .HasForeignKey(x => x.StockCountId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(x => x.Lines)
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasField("_lines"); 
        }
    }
}