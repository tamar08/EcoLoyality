using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;

namespace EcoPoints_version2.Profiles
{
    public class AccountProfile : Profile
    {
        public AccountProfile()
        {

            CreateMap<AccountResponseDto, Account>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<Account, AccountResponseDto>()
            .ForMember(d => d.AccountTypeName,
            o => o.MapFrom(s => s.AccountType.Code))
            .ForMember(d => d.AccountStatusName,
            o => o.MapFrom(s => s.Status.Code));
        }
    }
}