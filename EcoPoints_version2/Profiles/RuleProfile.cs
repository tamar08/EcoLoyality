using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;

namespace EcoPoints_version2.Profiles
{
    public class RuleProfile : Profile
    {
        public RuleProfile()
        {
            CreateMap<PointAccumulationRule, PointAccumulationRuleResponseDto>();

            CreateMap<CreatePointAccumulationRuleDto, PointAccumulationRule>();
            CreateMap<UpdatePointAccumulationRuleDto, PointAccumulationRule>();


            CreateMap<PointRedemptionRule, PointRedemptionRuleResponseDto>();

            CreateMap<CreatePointRedemptionRuleDto, PointRedemptionRule>();
            CreateMap<UpdatePointRedemptionRuleDto, PointRedemptionRule>();
        }
    }
}