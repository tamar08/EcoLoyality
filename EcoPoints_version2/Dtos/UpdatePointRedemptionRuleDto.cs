namespace EcoPoints_version2.Dtos
{
    public class UpdatePointRedemptionRuleDto
    {
        public int OrganizationId { get; set; }

        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;

        public int PointsRequired { get; set; }

        public int RedemptionRewardTypeId { get; set; }

        public int? MaxRedemptionsPerUser { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public bool IsActive { get; set; }
    }
}