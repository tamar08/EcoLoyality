namespace EcoPoints_version2.Data
{
    using EcoPoints_version2.Data.Configurations;
    using EcoPoints_version2.Entities;
    using Microsoft.EntityFrameworkCore;

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Card> Cards { get; set; }
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Operator> Operators { get; set; }
        public DbSet<PointTransaction> PointTransactions { get; set; }
        public DbSet<PointAccumulationRule> PointAccumulationRules { get; set; }
        public DbSet<PointRedemptionRule> PointRedemptionRules { get; set; }

        public DbSet<UserStatus> UserStatuses { get; set; }
        public DbSet<AccountStatus> AccountStatuses { get; set; }
        public DbSet<CardStatus> CardStatuses { get; set; }
        public DbSet<AccountType> AccountTypes { get; set; }
        public DbSet<OperatorRole> OperatorRoles { get; set; }
        public DbSet<AccumulationUnitType> AccumulationUnitTypes { get; set; }
        public DbSet<RedemptionRewardType> RedemptionRewardTypes { get; set; }
        public DbSet<TransactionType> TransactionTypes { get; set; }
        public DbSet<TransactionStatus> TransactionStatuses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Regular entity configurations
            modelBuilder.ApplyConfiguration(new AccountConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new CardConfiguration());
            modelBuilder.ApplyConfiguration(new OrganizationConfiguration());
            modelBuilder.ApplyConfiguration(new LocationConfiguration());
            modelBuilder.ApplyConfiguration(new OperatorConfiguration());
            modelBuilder.ApplyConfiguration(new PointTransactionConfiguration());
            modelBuilder.ApplyConfiguration(new PointAccumulationRuleConfiguration());
            modelBuilder.ApplyConfiguration(new PointRedemptionRuleConfiguration());

            // Lookup tables using generic BaseLookupConfiguration
            modelBuilder.ApplyConfiguration(new BaseLookupConfiguration<UserStatus>());
            modelBuilder.ApplyConfiguration(new BaseLookupConfiguration<AccountStatus>());
            modelBuilder.ApplyConfiguration(new BaseLookupConfiguration<CardStatus>());
            modelBuilder.ApplyConfiguration(new BaseLookupConfiguration<AccountType>());
            modelBuilder.ApplyConfiguration(new BaseLookupConfiguration<OperatorRole>());
            modelBuilder.ApplyConfiguration(new BaseLookupConfiguration<AccumulationUnitType>());
            modelBuilder.ApplyConfiguration(new BaseLookupConfiguration<RedemptionRewardType>());
            modelBuilder.ApplyConfiguration(new BaseLookupConfiguration<TransactionType>());
            modelBuilder.ApplyConfiguration(new BaseLookupConfiguration<TransactionStatus>());
        }
    }
}