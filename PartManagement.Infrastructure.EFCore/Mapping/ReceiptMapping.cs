using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.InventoryAgg.ReceiptAgg;

namespace PartManagement.Infrastructure.EFCore.Mapping
{
    public class ReceiptMapping : IEntityTypeConfiguration<Receipt>
    {
        public void Configure(EntityTypeBuilder<Receipt> builder)
        {
            builder.ToTable("Receipts");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Number).HasMaxLength(64).IsRequired();
            builder.Property(x => x.SupplierName).HasMaxLength(256);
            builder.Property(x => x.ReferenceDoc).HasMaxLength(128);
            builder.Property(x => x.Note).HasMaxLength(1024);

            builder.Property(x => x.Status).HasConversion<int>();
            builder.Property(x => x.OrganizationId).IsRequired();
            builder.Property(x => x.StoreId).IsRequired();
            builder.Property(x => x.IsActive).HasDefaultValue(true);

            builder.HasIndex(x => new { x.OrganizationId, x.Number }).IsUnique();
            builder.HasIndex(x => x.StoreId);
            builder.HasIndex(x => x.Status);

            builder.HasMany(x => x.Lines)
                .WithOne()
                .HasForeignKey(x => x.ReceiptId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(x => x.Lines)
                .UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasField("_lines");
            // اگر فیلد _lines است:
            // builder.Metadata.FindNavigation(nameof(Receipt.Lines))!
            //     .SetField("_lines");
        }
    }
}