namespace EcoPoints_version2.Dtos
{
    public class OperatorRegisterDto
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;

        public int LocationId { get; set; }
        public int OperatorRoleId { get; set; }
    }
}