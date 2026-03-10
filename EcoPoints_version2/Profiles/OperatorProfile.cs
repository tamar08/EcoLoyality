using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;

namespace EcoPoints_version2.Profiles
{
    public class OperatorProfile : Profile
    {
        public OperatorProfile()
        {
            CreateMap<Operator, OperatorResponseDto>();

            CreateMap<UpdateOperatorDto, Operator>();
        }
    }
}