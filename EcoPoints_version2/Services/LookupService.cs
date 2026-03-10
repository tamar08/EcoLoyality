using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;
using EcoPoints_version2.Repositories;

namespace EcoPoints_version2.Services
{
    public class LookupService<T> : ILookupService<T> where T : BaseLookup
    {
        private readonly IRepository<T> _repository;
        private readonly IMapper _mapper;

        public LookupService(IRepository<T> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<LookupResponseDto>> GetAllAsync()
        {
            var entities = await _repository.ListAllAsync();
            return _mapper.Map<List<LookupResponseDto>>(entities);
        }

        public async Task<LookupResponseDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return null;

            return _mapper.Map<LookupResponseDto>(entity);
        }

        public async Task<LookupResponseDto> CreateAsync(CreateLookupDto dto)
        {
            var entity = _mapper.Map<T>(dto);

            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();

            return _mapper.Map<LookupResponseDto>(entity);
        }

        public async Task<LookupResponseDto?> UpdateAsync(int id, UpdateLookupDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return null;

            _mapper.Map(dto, entity);

            _repository.Update(entity);
            await _repository.SaveChangesAsync();

            return _mapper.Map<LookupResponseDto>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return false;

            _repository.Delete(entity);
            await _repository.SaveChangesAsync();

            return true;
        }
    }
}