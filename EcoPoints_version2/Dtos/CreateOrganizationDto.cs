using System.ComponentModel.DataAnnotations;

namespace EcoPoints_version2.Dtos
{
    public class CreateOrganizationDto
    {
        [Required]
        [StringLength(50)]
        public string OrgIdentificationCode { get; set; } = null!;

        [Required]
        [StringLength(150)]
        public string OrgNameGE { get; set; } = null!;

        [Required]
        [StringLength(150)]
        public string OrgNameEN { get; set; } = null!;

        [Required]
        public string ContactName { get; set; } = null!;

        [Required]
        public string ContactSurname { get; set; } = null!;

        [Required]
        public string ContactPhone { get; set; } = null!;

        public string? Email { get; set; }
    }
}