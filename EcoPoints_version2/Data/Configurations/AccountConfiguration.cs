using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EcoPoints_version2.Entities;

namespace EcoPoints_version2.Data.Configurations
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("Accounts");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.AccountNumber)
                   .IsRequired();

            builder.HasIndex(x => x.AccountNumber)
                   .IsUnique();

            builder.Property(x => x.PointsBalance)
                   .IsRequired();

            builder.Property(x => x.CreatedAt)
                   .IsRequired();

            builder.HasOne(x => x.User)
                   .WithMany(x => x.Accounts)
                   .HasForeignKey(x => x.UserId);

            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasForeignKey(x => x.AccountStatusId);

            builder.HasOne(x => x.AccountType)
                   .WithMany()
                   .HasForeignKey(x => x.AccountTypeId);
        }
    }
}