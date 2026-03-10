using EcoPoints_version2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class BaseLookupConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseLookup
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code)
               .IsRequired()
               .HasMaxLength(30);

        builder.Property(x => x.Description)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(x => x.IsActive)
               .HasDefaultValue(true);
    }
}