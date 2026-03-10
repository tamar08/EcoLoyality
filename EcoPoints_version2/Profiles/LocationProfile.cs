using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;

namespace EcoPoints_version2.Profiles
{
    public class LocationProfile : Profile
    {
        public LocationProfile()
        {
            CreateMap<CreateLocationDto, Location>();

            CreateMap<UpdateLocationDto, Location>();

            CreateMap<Location, LocationResponseDto>()
                .ForMember(
                    dest => dest.OrganizationName,
                    opt => opt.MapFrom(src => src.Organization.OrgNameEN)
                );
        }
    }
}