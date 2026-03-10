using EcoPoints_version2.Dtos;
using EcoPoints_version2.Models;

namespace EcoPoints_version2.Services
{
    public interface ITransactionService
    {
        Task<PointTransactionResponseDto> CreateTransactionAsync(CreateTransactionDto dto);
        Task<PointTransactionResponseDto?> GetByIdAsync(int transactionId);
        Task<List<PointTransactionResponseDto>> GetByUserAsync(int userId);
        Task<List<PointTransactionResponseDto>> GetByCardAsync(int cardId);
        Task<List<PointTransactionResponseDto>> GetByAccountAsync(int accountId);
        Task<List<PointTransactionResponseDto>> FilterTransactionsAsync(
            int? userId = null,
            int? accountId = null,
            int? cardId = null,
            int? organizationId = null,
            int? transactionTypeId = null,
            DateTime? startDate = null,
            DateTime? endDate = null
        );
        Task<PagedResult<PointTransactionResponseDto>> GetPagedTransactionsAsync(int page, int pageSize);

        Task<int> GetTotalPointsAccumulatedAsync(int userId);
        Task<int> GetTotalPointsUsedAsync(int userId);
        Task<int> GetPointsBalanceAsync(int userId);

        Task<EcoImpactDto> CalculateEcoImpactAsync(int userId);
    }
}