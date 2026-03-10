namespace EcoPoints_version2.Dtos
{
    public class EcoImpactDto
    {
        public int TotalPointsAccumulated { get; set; }
        public int TreesPlanted { get; set; }
        public double PlasticSavedKg { get; set; }
        public double CO2OffsetKg { get; set; }
        public double WaterSavedLiters { get; set; }
        public string EcoRank { get; set; } = null!;
    }
}