namespace EcoPoints_version2.Dtos
{
    public class LookupResponseDto
    {
        public int Id { get; set; }

        public string Code { get; set; } = null!;

        public string Description { get; set; } = null!;

        public bool IsActive { get; set; }
    }
}