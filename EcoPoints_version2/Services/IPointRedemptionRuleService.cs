using EcoPoints_version2.Dtos;
using EcoPoints_version2.Models;

namespace EcoPoints_version2.Services
{
    public interface IPointRedemptionRuleService
    {
        Task<PointRedemptionRuleResponseDto> CreateAsync(CreatePointRedemptionRuleDto dto);

        Task<PointRedemptionRuleResponseDto?> UpdateAsync(int id, UpdatePointRedemptionRuleDto dto);

        Task<bool> DeleteAsync(int id);

        Task<PointRedemptionRuleResponseDto?> GetByIdAsync(int id);

        Task<List<PointRedemptionRuleResponseDto>> GetAllAsync();

        Task<PagedResult<PointRedemptionRuleResponseDto>> GetPagedAsync(int page, int pageSize);

        Task<List<PointRedemptionRuleResponseDto>> GetByOrganizationAsync(int organizationId);

        Task<List<PointRedemptionRuleResponseDto>> GetActiveByOrganizationAsync(int organizationId);

        Task<List<PointRedemptionRuleResponseDto>> GetByRedemptionRewardTypeAsync(int accumulationUnitTypeId);

        Task<List<PointRedemptionRuleResponseDto>> GetActiveByRedemptionRewardTypeAsync(int accumulationUnitTypeId);

    }
}