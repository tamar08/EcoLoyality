using EcoPoints_version2.Dtos;
using EcoPoints_version2.Models;

namespace EcoPoints_version2.Services
{
    public interface IUserService
    {
        Task<UserResponseDto?> GetByIdAsync(int userId);
        Task<UserResponseDto?> GetByPersonalNumberAsync(string personalNumber); 
        Task<UserResponseDto?> UpdateProfileAsync(int userId, UpdateUserProfileDto dto);

        Task<bool> ActivateUserAsync(int userId);
        Task<bool> BlockUserAsync(int userId);
        Task<bool> SuspendUserAsync(int userId);
        Task<bool> CloseUserAsync(int userId);

        Task<List<UserResponseDto>> GetAllUsersAsync();
        Task<PagedResult<UserResponseDto>> GetPagedUsersAsync(int page, int pageSize); 
    }
}