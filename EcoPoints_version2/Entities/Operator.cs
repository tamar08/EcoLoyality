namespace EcoPoints_version2.Entities
{
    public class Operator
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;

        public int LocationId { get; set; }
        public Location Location { get; set; } = null!;

        public int OperatorRoleId { get; set; }
        public OperatorRole Role { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<PointTransaction> Transactions { get; set; } = new List<PointTransaction>();
    }
}