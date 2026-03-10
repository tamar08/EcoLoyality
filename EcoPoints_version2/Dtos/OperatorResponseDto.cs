namespace EcoPoints_version2.Dtos
{
    public class OperatorResponseDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int LocationId { get; set; }
        public string LocationName { get; set; } = null!;
        public int OperatorRoleId { get; set; }
        public string RoleName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}