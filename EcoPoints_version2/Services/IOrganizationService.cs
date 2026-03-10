using EcoPoints_version2.Dtos;
using EcoPoints_version2.Models;

namespace EcoPoints_version2.Services
{
    public interface IOrganizationService
    {
        Task<List<OrganizationResponseDto>> GetAllAsync();
        Task<OrganizationResponseDto?> GetByIdAsync(int id);
        Task<OrganizationResponseDto> CreateAsync(CreateOrganizationDto dto);
        Task<OrganizationResponseDto?> UpdateAsync(int id, UpdateOrganizationDto dto);
        Task<bool> DeleteAsync(int id);

        Task<PagedResult<OrganizationResponseDto>> GetPagedAsync(int page, int pageSize);
        Task<List<OrganizationResponseDto>> GetByNameAsync(string name);
    }
}