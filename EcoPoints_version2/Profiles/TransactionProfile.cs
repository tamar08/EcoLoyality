using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;

public class TransactionProfile : Profile
{
    public TransactionProfile()
    {
        CreateMap<PointTransaction, PointTransactionResponseDto>();

        CreateMap<CreateTransactionDto, PointTransaction>()
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));
    }
}