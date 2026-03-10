using EcoPoints_version2.Dtos;

namespace EcoPoints_version2.Services
{
    public interface IAuthorizationService
    {
        Task<bool> RegisterUserAsync(UserRegisterDto dto);
        Task<bool> RegisterOperatorAsync(OperatorRegisterDto dto);
        Task<LoginResponseDto?> LoginUserAsync(UserLoginDto dto);
        Task<LoginResponseDto?> LoginOperatorAsync(OperatorLoginDto dto);
    }
}