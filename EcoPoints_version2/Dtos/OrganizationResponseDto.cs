public class OrganizationResponseDto
{
    public int Id { get; set; }

    public string OrgIdentificationCode { get; set; } = null!;

    public string OrgNameGE { get; set; } = null!;

    public string OrgNameEN { get; set; } = null!;

    public string ContactName { get; set; } = null!;

    public string ContactSurname { get; set; } = null!;

    public string ContactPhone { get; set; } = null!;

    public string? Email { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }
}