namespace EcoPoints_version2.Entities
{
    public class Card
    {
        public int Id { get; set; }

        public string CardNumber { get; set; } = null!;

        public int CardStatusId { get; set; }
        public CardStatus Status { get; set; } = null!;

        public int AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
        public DateTime IssuedAt { get; set; }
        public DateTime ModifiedAt { get; set; }

        public ICollection<PointTransaction> Transactions { get; set; } = new List<PointTransaction>();
    }
}