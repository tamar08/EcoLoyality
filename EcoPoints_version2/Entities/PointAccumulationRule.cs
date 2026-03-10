namespace EcoPoints_version2.Entities
{
    public class PointAccumulationRule
    {
        public int Id { get; set; }

        public int OrganizationId { get; set; }
        public Organization Organization { get; set; } = null!;

        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        public decimal PointsPerUnit { get; set; }

        public int AccumulationUnitTypeId { get; set; }
        public AccumulationUnitType AccumulationUnitType { get; set; } = null!;

        public decimal? MinAmount { get; set; }
        public int? MaxPointsPerTransaction { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}