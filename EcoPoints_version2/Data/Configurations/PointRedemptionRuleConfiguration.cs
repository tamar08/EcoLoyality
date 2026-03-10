using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EcoPoints_version2.Entities;

public class PointRedemptionRuleConfiguration : IEntityTypeConfiguration<PointRedemptionRule>
{
    public void Configure(EntityTypeBuilder<PointRedemptionRule> builder)
    {
        builder.ToTable("PointRedemptionRules");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
               .IsRequired()
               .HasMaxLength(100);

        builder.Property(x => x.Description)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(x => x.PointsRequired)
               .IsRequired();

        builder.HasOne(x => x.Organization)
               .WithMany()
               .HasForeignKey(x => x.OrganizationId);

        builder.HasOne(x => x.RedemptionRewardType)
               .WithMany()
               .HasForeignKey(x => x.RedemptionRewardTypeId);
    }
}