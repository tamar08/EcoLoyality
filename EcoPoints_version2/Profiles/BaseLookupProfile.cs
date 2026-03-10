using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;

namespace EcoPoints_version2.Profiles
{
    public class BaseLookupProfile : Profile
    {
        public BaseLookupProfile()
        {
            CreateMap<BaseLookup, LookupResponseDto>();

            CreateMap<CreateLookupDto, UserStatus>();
            CreateMap<CreateLookupDto, AccountStatus>();
            CreateMap<CreateLookupDto, CardStatus>();
            CreateMap<CreateLookupDto, AccountType>();
            CreateMap<CreateLookupDto, OperatorRole>();
            CreateMap<CreateLookupDto, AccumulationUnitType>();
            CreateMap<CreateLookupDto, RedemptionRewardType>();
            CreateMap<CreateLookupDto, TransactionType>();
            CreateMap<CreateLookupDto, TransactionStatus>();

            CreateMap<UpdateLookupDto, BaseLookup>();
        }
    }
}