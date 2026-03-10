namespace EcoPoints_version2.Dtos
{
    public class UpdateOperatorDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int LocationId { get; set; }
        public int OperatorRoleId { get; set; }
        public bool IsActive { get; set; }
    }
}