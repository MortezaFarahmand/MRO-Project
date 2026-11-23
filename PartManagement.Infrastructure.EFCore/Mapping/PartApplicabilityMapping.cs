using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PartManagement.Domain.PartAgg;
using System;

namespace PartManagement.Infrastructure.EFCore.Mapping
{
    public class PartApplicabilityMapping : IEntityTypeConfiguration<PartApplicability>
    {
        public void Configure(EntityTypeBuilder<PartApplicability> builder)
        {
            builder.ToTable("PartApplicabilities");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Level).IsRequired();

            builder.HasIndex(x => new { x.PartId, x.Level, x.AircraftTypeId, 
                x.AircraftModelId, x.AircraftRegisterId });
        }
    }
}