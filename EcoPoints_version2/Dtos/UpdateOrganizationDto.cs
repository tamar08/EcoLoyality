public class UpdateOrganizationDto
{
    public string OrgNameGE { get; set; } = null!;
    public string OrgNameEN { get; set; } = null!;
    public string ContactName { get; set; } = null!;
    public string ContactSurname { get; set; } = null!;
    public string ContactPhone { get; set; } = null!;
    public string? Email { get; set; }
    public bool IsActive { get; set; }
}