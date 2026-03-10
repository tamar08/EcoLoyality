public class UpdateLocationDto
{
    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string City { get; set; } = null!;

    public int OrganizationId { get; set; }
}