using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EcoPoints_version2.Entities;

public class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("Locations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(x => x.Address)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(x => x.City)
               .IsRequired()
               .HasMaxLength(100);

        builder.HasOne(x => x.Organization)
               .WithMany(x => x.Locations)
               .HasForeignKey(x => x.OrganizationId);
    }
}