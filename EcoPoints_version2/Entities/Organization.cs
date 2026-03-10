using System.ComponentModel.DataAnnotations;

namespace EcoPoints_version2.Entities
{
    public class Organization
    {
        public int Id { get; set; }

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
        [StringLength(50)]
        public string ContactName { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string ContactSurname { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string ContactPhone { get; set; } = null!;

        [StringLength(100)]
        public string? Email { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        public ICollection<Location> Locations { get; set; } = new List<Location>();
    }
}