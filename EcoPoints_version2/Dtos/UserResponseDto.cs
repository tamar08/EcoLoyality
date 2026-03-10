namespace EcoPoints_version2.Dtos
{
    public class UserResponseDto
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public string PersonalNumber { get; set; } = null!;

        public DateTime BirthDate { get; set; }
        public char Sex { get; set; }

        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;

        public int UserStatusId { get; set; }
        public string StatusName { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }
    }
}