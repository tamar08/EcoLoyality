namespace EcoPoints_version2.Dtos
{
    public class PointAccumulationRuleResponseDto
    {
        public int Id { get; set; }

        public int OrganizationId { get; set; }

        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        public decimal PointsPerUnit { get; set; }

        public int AccumulationUnitTypeId { get; set; }

        public decimal? MinAmount { get; set; }
        public int? MaxPointsPerTransaction { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; }
    }
}