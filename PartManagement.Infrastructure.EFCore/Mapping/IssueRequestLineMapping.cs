using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.InventoryAgg.IssueRequestAgg;

namespace PartManagement.Infrastructure.EFCore.Mapping.Inventory
{
    public class IssueRequestLineMapping : IEntityTypeConfiguration<IssueRequestLine>
    {
        public void Configure(EntityTypeBuilder<IssueRequestLine> builder)
        {
            builder.ToTable("IssueRequestLines");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.IssueRequestId).IsRequired();
            builder.Property(x => x.PartId).IsRequired();
            builder.Property(x => x.QuantityRequested).HasColumnType("decimal(18,4)");
            builder.Property(x => x.QuantityApproved).HasColumnType("decimal(18,4)");
            builder.Property(x => x.Note).HasMaxLength(512).IsRequired(false);

            builder.HasIndex(x => x.IssueRequestId);
        }
    }
}