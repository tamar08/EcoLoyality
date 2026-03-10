namespace EcoPoints_version2.Entities
{
    public class PointRedemptionRule
    {
        public int Id { get; set; }

        public int OrganizationId { get; set; }
        public Organization Organization { get; set; } = null!;

        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        public int PointsRequired { get; set; }

        public int RedemptionRewardTypeId { get; set; }
        public RedemptionRewardType RedemptionRewardType { get; set; } = null!;

        public int? MaxRedemptionsPerUser { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}