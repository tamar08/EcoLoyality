namespace EcoPoints_version2.Dtos
{
    public class AccountResponseDto
    {
        public int Id { get; set; }

        public string AccountNumber { get; set; } = null!;

        public int PointsBalance { get; set; }

        public int UserId { get; set; }

        public int AccountStatusId { get; set; }
        public string AccountStatusName { get; set; } = null!;

        public int AccountTypeId { get; set; }
        public string AccountTypeName { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }
    }
}