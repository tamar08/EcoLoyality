using EcoPoints_version2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcoPoints_version2.Data.Configurations
{
    public class PointTransactionConfiguration : IEntityTypeConfiguration<PointTransaction>
    {
        public void Configure(EntityTypeBuilder<PointTransaction> builder)
        {
            builder.ToTable("PointTransactions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Points)
                   .IsRequired();

            builder.Property(x => x.CreatedAt)
                   .IsRequired();

            builder.HasOne(x => x.Account)
                   .WithMany(x => x.Transactions)
                   .HasForeignKey(x => x.AccountId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Card)
                   .WithMany(x => x.Transactions)
                   .HasForeignKey(x => x.CardId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Location)
                   .WithMany(x => x.Transactions)
                   .HasForeignKey(x => x.LocationId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Operator)
                   .WithMany(x => x.Transactions)
                   .HasForeignKey(x => x.OperatorId)
                   .IsRequired(false)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.TransactionType)
                   .WithMany()
                   .HasForeignKey(x => x.TransactionTypeId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Status)
                   .WithMany()
                   .HasForeignKey(x => x.TransactionStatusId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}