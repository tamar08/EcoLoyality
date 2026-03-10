namespace EcoPoints_version2.Dtos
{
    public class PointTransactionResponseDto
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public int CardId { get; set; }
        public int LocationId { get; set; }
        public int? OperatorId { get; set; }
        public int Points { get; set; }
        public int TransactionTypeId { get; set; }
        public string TransactionTypeName { get; set; } = null!;
        public int? AccumulationRuleId { get; set; }
        public int? RedemptionRuleId { get; set; }
        public int TransactionStatusId { get; set; }
        public string TransactionStatusName { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}