using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;

namespace EcoPoints_version2.Profiles
{
    public class CardProfile : Profile
    {
        public CardProfile()
        {
            CreateMap<Card, CardResponseDto>();
        }
    }
}