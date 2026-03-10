using EcoPoints_version2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcoPoints_version2.Data.Configurations
{
    public class CardConfiguration : IEntityTypeConfiguration<Card>
    {
        public void Configure(EntityTypeBuilder<Card> builder)
        {
            builder.ToTable("Cards");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CardNumber)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.HasIndex(x => x.CardNumber)
                   .IsUnique();

            builder.HasOne(x => x.Account)
                   .WithMany(x => x.Cards)
                   .HasForeignKey(x => x.AccountId);

            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasForeignKey(x => x.CardStatusId);
        }
    }
}