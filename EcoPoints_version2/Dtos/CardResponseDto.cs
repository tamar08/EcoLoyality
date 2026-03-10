namespace EcoPoints_version2.Dtos
{
    public class CardResponseDto
    {
        public int Id { get; set; }

        public string CardNumber { get; set; } = null!;

        public int CardStatusId { get; set; }
        public string CardStatusName { get; set; } = null!;

        public int AccountId { get; set; }

        public DateTime IssuedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }
    }
}