using EcoPoints_version2.Dtos;
using EcoPoints_version2.Models;

namespace EcoPoints_version2.Services
{
    public interface IOperatorService
    {
        Task<OperatorResponseDto?> UpdateAsync(int id, UpdateOperatorDto dto);
        Task<bool> DeleteAsync(int id);
        Task<OperatorResponseDto?> GetByIdAsync(int id);
        Task<List<OperatorResponseDto>> GetAllAsync();
        Task<PagedResult<OperatorResponseDto>> GetPagedAsync(int page, int pageSize);
        Task<List<OperatorResponseDto>> GetByLocationAsync(int locationId);
        Task<List<OperatorResponseDto>> GetActiveByLocationAsync(int locationId);
    }
}