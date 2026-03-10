using System.ComponentModel.DataAnnotations;

namespace EcoPoints_version2.Dtos
{
    public class CreateLookupDto
    {
        [Required]
        [StringLength(30)]
        public string Code { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Description { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }
}