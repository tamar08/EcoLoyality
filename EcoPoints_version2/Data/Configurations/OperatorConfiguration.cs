using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EcoPoints_version2.Entities;

public class OperatorConfiguration : IEntityTypeConfiguration<Operator>
{
    public void Configure(EntityTypeBuilder<Operator> builder)
    {
        builder.ToTable("Operators");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FirstName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(x => x.LastName)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(x => x.Email)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(x => x.PasswordHash)
               .IsRequired();

        builder.HasOne(x => x.Location)
               .WithMany(x => x.Operators)
               .HasForeignKey(x => x.LocationId);

        builder.HasOne(x => x.Role)
               .WithMany()
               .HasForeignKey(x => x.OperatorRoleId);
    }
}