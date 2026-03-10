using EcoPoints_version2.Dtos;
using EcoPoints_version2.Models;

namespace EcoPoints_version2.Services
{
    public interface ILocationService
    {
        Task<LocationResponseDto> CreateAsync(CreateLocationDto dto);

        Task<LocationResponseDto?> UpdateAsync(int id, UpdateLocationDto dto);

        Task<bool> DeleteAsync(int id);

        Task<LocationResponseDto?> GetByIdAsync(int id);

        Task<List<LocationResponseDto>> GetAllAsync();

        Task<PagedResult<LocationResponseDto>> GetPagedAsync(int page, int pageSize);

        Task<PagedResult<LocationResponseDto>> GetByOrganizationPagedAsync(
            int organizationId,
            int page,
            int pageSize
        );
    }
}