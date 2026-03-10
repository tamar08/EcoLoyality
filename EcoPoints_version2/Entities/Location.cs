namespace EcoPoints_version2.Entities
{
    public class Location
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Address { get; set; } = null!;
        public string City { get; set; } = null!;

        public int OrganizationId { get; set; }
        public Organization Organization { get; set; } = null!;

        public ICollection<Operator> Operators { get; set; } = new List<Operator>();

        public ICollection<PointTransaction> Transactions { get; set; } = new List<PointTransaction>();
    }
}