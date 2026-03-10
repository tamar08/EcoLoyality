using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EcoPoints_version2.Entities;

public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
{
    public void Configure(EntityTypeBuilder<Organization> builder)
    {
        builder.ToTable("Organizations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OrgIdentificationCode)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(x => x.OrgNameGE)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(x => x.OrgNameEN)
               .IsRequired()
               .HasMaxLength(150);

        builder.Property(x => x.ContactName)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(x => x.ContactSurname)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(x => x.ContactPhone)
               .IsRequired()
               .HasMaxLength(20);

        builder.Property(x => x.Email)
               .HasMaxLength(100);
    }
}