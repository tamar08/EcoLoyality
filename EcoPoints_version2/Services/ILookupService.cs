using EcoPoints_version2.Dtos;

namespace EcoPoints_version2.Services
{
    public interface ILookupService<T>
    {
        Task<IReadOnlyList<LookupResponseDto>> GetAllAsync();
        Task<LookupResponseDto?> GetByIdAsync(int id);
        Task<LookupResponseDto> CreateAsync(CreateLookupDto dto);
        Task<LookupResponseDto?> UpdateAsync(int id, UpdateLookupDto dto);
        Task<bool> DeleteAsync(int id);
    }
}