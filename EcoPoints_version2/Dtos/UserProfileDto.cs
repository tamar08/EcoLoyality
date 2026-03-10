namespace EcoPoints_version2.Dtos
{
    public class UserProfileDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;

        public string PersonalNumber { get; set; } = null!;

        public DateTime BirthDate { get; set; }

        public char Sex { get; set; }

        public string PhoneNumber { get; set; } = null!;

        public string Email { get; set; } = null!;

        public int AccountsCount { get; set; }

        public int TotalPoints { get; set; }
    }
}