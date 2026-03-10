using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;

namespace EcoPoints_version2.Profiles
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserResponseDto>();

            CreateMap<UpdateUserProfileDto, User>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}