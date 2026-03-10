namespace EcoPoints_version2.Dtos
{
    public class LocationResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string Address { get; set; } = null!;

        public string City { get; set; } = null!;

        public int OrganizationId { get; set; }

        public string OrganizationName { get; set; } = null!;
    }
}
