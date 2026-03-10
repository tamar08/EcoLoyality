using EcoPoints_version2.Dtos;
using EcoPoints_version2.Models;

namespace EcoPoints_version2.Services
{
    public interface IPointAccumulationRuleService
    {
        Task<PointAccumulationRuleResponseDto> CreateAsync(CreatePointAccumulationRuleDto dto);

        Task<PointAccumulationRuleResponseDto?> UpdateAsync(int id, UpdatePointAccumulationRuleDto dto);

        Task<bool> DeleteAsync(int id);

        Task<PointAccumulationRuleResponseDto?> GetByIdAsync(int id);

        Task<List<PointAccumulationRuleResponseDto>> GetAllAsync();

        Task<PagedResult<PointAccumulationRuleResponseDto>> GetPagedAsync(int page, int pageSize);

        Task<List<PointAccumulationRuleResponseDto>> GetByOrganizationAsync(int organizationId);

        Task<List<PointAccumulationRuleResponseDto>> GetActiveByOrganizationAsync(int organizationId);

        Task<List<PointAccumulationRuleResponseDto>> GetByUnitTypeAsync(int accumulationUnitTypeId);

        Task<List<PointAccumulationRuleResponseDto>> GetActiveByUnitTypeAsync(int accumulationUnitTypeId);
    }
}