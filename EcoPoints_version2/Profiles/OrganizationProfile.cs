using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;

namespace EcoPoints_version2.Profiles
{
    public class OrganizationProfile : Profile
    {
        public OrganizationProfile()
        {
            CreateMap<CreateOrganizationDto, Organization>();

            CreateMap<UpdateOrganizationDto, Organization>();

            CreateMap<Organization, OrganizationResponseDto>();
        }
    }
}