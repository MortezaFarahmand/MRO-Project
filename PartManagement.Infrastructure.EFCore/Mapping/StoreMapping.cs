using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.Stock.StoreAgg;
using PartManagement.Domain.StockAgg.StoreAgg.Enums;

namespace PartManagement.Infrastructure.EFCore.Mapping
{
    public class StoreMapping : IEntityTypeConfiguration<Store>
    {
        public void Configure(EntityTypeBuilder<Store> builder)
        {
            builder.ToTable("Stores");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name).HasMaxLength(256).IsRequired();
            builder.Property(x => x.NameFa).HasMaxLength(256);
            builder.Property(x => x.Code).HasMaxLength(10).IsRequired();
            builder.Property(x => x.ColorCode).HasMaxLength(20);
            builder.Property(x => x.Description).HasMaxLength(500);

            builder.HasOne(x => x.DefaultStockType)
                .WithMany(x => x.Stores_DefaultStockType)
                .HasForeignKey(x => x.DefaultStockTypeId)
                .OnDelete(DeleteBehavior.Restrict); // خیلی مهم;



            ////////////////////////Store Policies/////////////////////////
            builder.OwnsOne(x => x.ReceivingPolicy, rp =>
            {
                rp.Property(p => p.InspectionMode).HasColumnName("Receiving_InspectionMode");
                rp.Property(p => p.InspectionDeadlineHours).HasColumnName("Receiving_DeadlineHours");
                rp.Property(p => p.AllowOneStepReceiveAndInspect).HasColumnName("Receiving_AllowOneStep");
                rp.Property(p => p.DefaultReceivingHoldZoneId).HasColumnName("Receiving_HoldZoneId");

                rp.Property(p => p.IssueRequestEnforcement)
                    .HasColumnName("Receiving_IssueRequestEnforcement")
                    .IsRequired()
                    .HasDefaultValue(IssueRequestEnforcement.Off);

                // مهم: StoreId را map نکنید
                rp.Ignore(p => p.StoreId);
            });

            builder.OwnsOne(x => x.PlacementPolicy, pp =>
            {
                pp.WithOwner().HasForeignKey("StoreId");

                pp.OwnsMany(p => p.Criteria, c =>
                {
                    c.ToTable("StorePlacementCriteria");
                    c.WithOwner().HasForeignKey("StoreId");

                    c.Property<int>("Id").ValueGeneratedOnAdd();
                    c.HasKey("Id");

                    // پراپرتی CLR = Type  →  ستون = CriterionType
                    c.Property(x => x.Type)
                        .HasColumnName("CriterionType")
                        .IsRequired();

                    c.Property(x => x.Enforcement)
                        .HasColumnName("Enforcement")
                        .IsRequired();

                    c.Property(x => x.Priority)
                        .HasColumnName("Priority")
                        .IsRequired();

                    c.HasIndex("StoreId", "Type").IsUnique();
                });

                pp.Navigation(p => p.Criteria)
                    .HasField("_criteria")
                    .UsePropertyAccessMode(PropertyAccessMode.Field);
            });
        }
    }
}
