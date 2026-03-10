using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EcoPoints_version2.Entities;

public class PointAccumulationRuleConfiguration : IEntityTypeConfiguration<PointAccumulationRule>
{
    public void Configure(EntityTypeBuilder<PointAccumulationRule> builder)
    {
        builder.ToTable("PointAccumulationRules");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(x => x.Description)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(x => x.PointsPerUnit)
               .IsRequired();

        builder.Property(x => x.PointsPerUnit)
       .HasColumnType("decimal(18,2)")
       .IsRequired();

        builder.Property(x => x.MinAmount)
               .HasColumnType("decimal(18,2)");

        builder.HasOne(x => x.Organization)
               .WithMany()
               .HasForeignKey(x => x.OrganizationId);

        builder.HasOne(x => x.AccumulationUnitType)
               .WithMany()
               .HasForeignKey(x => x.AccumulationUnitTypeId);
    }
}