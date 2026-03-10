namespace EcoPoints_version2.Dtos
{
    public class CreateTransactionDto
    {
        public int AccountId { get; set; }
        public int CardId { get; set; }
        public int LocationId { get; set; }
        public int OperatorId { get; set; }
        public int Points { get; set; }
        public int TransactionTypeId { get; set; }
        public int? AccumulationRuleId { get; set; }
        public int? RedemptionRuleId { get; set; }
        public string? Description { get; set; }
    }
}