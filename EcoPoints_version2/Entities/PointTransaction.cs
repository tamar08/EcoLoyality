namespace EcoPoints_version2.Entities
{
    public class PointTransaction
    {
        public int Id { get; set; }

        public int AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public int CardId { get; set; }
        public Card Card { get; set; } = null!;

        public int LocationId { get; set; }
        public Location Location { get; set; } = null!;

        public int? OperatorId { get; set; }
        public Operator? Operator { get; set; }

        public int Points { get; set; }

        public int TransactionTypeId { get; set; }
        public TransactionType TransactionType { get; set; } = null!;

        public int? AccumulationRuleId { get; set; }
        public PointAccumulationRule? AccumulationRule { get; set; }

        public int? RedemptionRuleId { get; set; }
        public PointRedemptionRule? RedemptionRule { get; set; }

        public int TransactionStatusId { get; set; }
        public TransactionStatus Status { get; set; } = null!;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}