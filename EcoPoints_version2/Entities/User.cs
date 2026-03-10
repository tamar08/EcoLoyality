namespace EcoPoints_version2.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;

        public string PersonalNumber { get; set; } = null!;

        public DateTime BirthDate { get; set; }
        public char Sex { get; set; }

        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public int UserStatusId { get; set; }
        public UserStatus Status { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
        public DateTime ModifiedAt { get; set; }

        public ICollection<Account> Accounts { get; set; } = new List<Account>();
    }
}