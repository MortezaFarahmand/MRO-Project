using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.InventoryAgg.PutawayAgg;

namespace PartManagement.Infrastructure.EFCore.Mapping
{
    public class PutawayMapping : IEntityTypeConfiguration<Putaway>
    {
        public void Configure(EntityTypeBuilder<Putaway> builder)
        {
            builder.ToTable("Putaways");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Number).HasMaxLength(64).IsRequired();
            builder.Property(x => x.SourceType).HasMaxLength(64);
            builder.Property(x => x.Note).HasMaxLength(1000);

            builder.HasIndex(x => new { x.OrganizationId, x.Number }).IsUnique();
            builder.HasIndex(x => x.StoreId);
            builder.HasIndex(x => x.Status);

            builder.HasMany(x => x.Lines)
                .WithOne()
                .HasForeignKey(x => x.PutawayId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(x => x.Lines)
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasField("_lines");
        }
    }
}