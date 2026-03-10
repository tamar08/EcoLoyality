namespace EcoPoints_version2.Entities
{
    public class Account
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; } = null!;

        public int AccountStatusId { get; set; }
        public AccountStatus Status { get; set; } = null!;

        public int AccountTypeId { get; set; }
        public AccountType AccountType { get; set; } = null!;

        public int PointsBalance { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }

        public ICollection<Card> Cards { get; set; } = new List<Card>();
        public ICollection<PointTransaction> Transactions { get; set; } = new List<PointTransaction>();
    }
}