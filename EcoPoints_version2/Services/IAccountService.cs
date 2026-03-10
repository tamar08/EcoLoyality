using EcoPoints_version2.Dtos;
using EcoPoints_version2.Models;

namespace EcoPoints_version2.Services
{
    public interface IAccountService
    {
        Task<AccountResponseDto?> GetByIdAsync(int accountId);
        Task<List<AccountResponseDto>> GetByUserIdAsync(int userId);
        Task<int> GetPointsBalanceAsync(int accountId);
        Task<int> GetTotalPointsBalanceByUserAsync(int userId);
        Task<AccountResponseDto?> LinkAccountToUserAsync(int userId, int accountTypeId);
        Task<AccountResponseDto?> UpdateAccountStatusAsync(int accountId, int statusId);
        Task<PagedResult<AccountResponseDto>> GetPagedAccountsAsync(int page, int pageSize);
    }
}