using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.InventoryAgg.ReceiptAgg;

namespace PartManagement.Infrastructure.EFCore.Mapping
{
    public class ReceiptLineMapping : IEntityTypeConfiguration<ReceiptLine>
    {
        public void Configure(EntityTypeBuilder<ReceiptLine> builder)
        {
            builder.ToTable("ReceiptLines");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.PartNumber).HasMaxLength(64).IsRequired(false);
            builder.Property(x => x.Unit).HasMaxLength(32).IsRequired(false);
            builder.Property(x => x.SerialNumber).HasMaxLength(64).IsRequired(false);
            builder.Property(x => x.BatchNumber).HasMaxLength(64).IsRequired(false);
            builder.Property(x => x.RejectReason).HasMaxLength(512).IsRequired(false);
            builder.Property(x => x.Status).HasConversion<int>();
            builder.Property(x => x.QtyExpected).HasPrecision(18, 4);
            builder.Property(x => x.QtyAccepted).HasPrecision(18, 4);

            builder.HasIndex(x => x.ReceiptId);
            builder.HasIndex(x => x.PartId);
        }
    }
}