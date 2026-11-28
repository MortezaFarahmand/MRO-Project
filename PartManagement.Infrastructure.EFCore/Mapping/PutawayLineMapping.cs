using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.InventoryAgg.PutawayAgg;

namespace PartManagement.Infrastructure.EFCore.Mapping
{
    public class PutawayLineMapping : IEntityTypeConfiguration<PutawayLine>
    {
        public void Configure(EntityTypeBuilder<PutawayLine> builder)
        {
            builder.ToTable("PutawayLines");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Quantity).HasPrecision(18, 4);
            builder.Property(x => x.SerialNumber).HasMaxLength(64);
            builder.Property(x => x.BatchNumber).HasMaxLength(64);

            builder.HasIndex(x => x.PutawayId);
            builder.HasIndex(x => x.InventoryItemId);
        }
    }
}