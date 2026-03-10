namespace EcoPoints_version2.Services
{
    using AutoMapper;
    using EcoPoints_version2.Dtos;
    using EcoPoints_version2.Entities;
    using EcoPoints_version2.Models;
    using EcoPoints_version2.Repositories;
    using Microsoft.EntityFrameworkCore;

    public class OperatorService : IOperatorService
    {
        private readonly IRepository<Operator> _operatorRepository;
        private readonly IRepository<Location> _locationRepository;
        private readonly IRepository<OperatorRole> _roleRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<OperatorService> _logger;

        public OperatorService(
            IRepository<Operator> operatorRepository,
            IRepository<Location> locationRepository,
            IRepository<OperatorRole> roleRepository,
            IMapper mapper,
            ILogger<OperatorService> logger)
        {
            _operatorRepository = operatorRepository;
            _locationRepository = locationRepository;
            _roleRepository = roleRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<OperatorResponseDto?> UpdateAsync(int id, UpdateOperatorDto dto)
        {
            _logger.LogInformation("Updating operator {OperatorId}", id);

            try
            {
                var op = await _operatorRepository.GetByIdAsync(id);
                if (op == null)
                {
                    _logger.LogWarning("Operator {OperatorId} not found", id);
                    return null;
                }

                var locationExists = await _locationRepository.Query().AnyAsync(l => l.Id == dto.LocationId);
                if (!locationExists)
                {
                    _logger.LogWarning("Location {LocationId} not found while updating operator {OperatorId}", dto.LocationId, id);
                    throw new ArgumentException("Location does not exist");
                }

                var roleExists = await _roleRepository.Query().AnyAsync(r => r.Id == dto.OperatorRoleId);
                if (!roleExists)
                {
                    _logger.LogWarning("Operator role {RoleId} not found while updating operator {OperatorId}", dto.OperatorRoleId, id);
                    throw new ArgumentException("Operator role does not exist");
                }

                _mapper.Map(dto, op);
                _operatorRepository.Update(op);
                await _operatorRepository.SaveChangesAsync();

                _logger.LogInformation("Operator {OperatorId} updated successfully", id);

                return _mapper.Map<OperatorResponseDto>(op);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating operator {OperatorId}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            _logger.LogInformation("Deleting operator {OperatorId}", id);

            try
            {
                var op = await _operatorRepository.GetByIdAsync(id);
                if (op == null)
                {
                    _logger.LogWarning("Operator {OperatorId} not found", id);
                    return false;
                }

                _operatorRepository.Delete(op);
                await _operatorRepository.SaveChangesAsync();

                _logger.LogInformation("Operator {OperatorId} deleted successfully", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting operator {OperatorId}", id);
                throw;
            }
        }

        public async Task<OperatorResponseDto?> GetByIdAsync(int id)
        {
            _logger.LogInformation("Fetching operator {OperatorId}", id);

            try
            {
                var op = await _operatorRepository.GetByIdAsync(id);
                if (op == null)
                {
                    _logger.LogWarning("Operator {OperatorId} not found", id);
                    return null;
                }

                _logger.LogInformation("Operator {OperatorId} retrieved successfully", id);
                return _mapper.Map<OperatorResponseDto>(op);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching operator {OperatorId}", id);
                throw;
            }
        }

        public async Task<List<OperatorResponseDto>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all operators");

            try
            {
                var ops = await _operatorRepository.ListAllAsync();
                _logger.LogInformation("{Count} operators retrieved", ops.Count);
                return _mapper.Map<List<OperatorResponseDto>>(ops);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving operators");
                throw;
            }
        }

        public async Task<PagedResult<OperatorResponseDto>> GetPagedAsync(int page, int pageSize)
        {
            _logger.LogInformation("Fetching operators page {Page} size {PageSize}", page, pageSize);

            try
            {
                var query = _operatorRepository.Query();
                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                var ops = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                _logger.LogInformation("Page {Page} returned {Count} operators", page, ops.Count);

                return new PagedResult<OperatorResponseDto>
                {
                    Items = _mapper.Map<List<OperatorResponseDto>>(ops),
                    TotalCount = totalCount,
                    TotalPages = totalPages
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving paged operators");
                throw;
            }
        }

        public async Task<List<OperatorResponseDto>> GetByLocationAsync(int locationId)
        {
            _logger.LogInformation("Fetching operators for location {LocationId}", locationId);

            try
            {
                var ops = await _operatorRepository.Query()
                    .Where(o => o.LocationId == locationId)
                    .ToListAsync();

                _logger.LogInformation("{Count} operators retrieved for location {LocationId}", ops.Count, locationId);

                return _mapper.Map<List<OperatorResponseDto>>(ops);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching operators for location {LocationId}", locationId);
                throw;
            }
        }

        public async Task<List<OperatorResponseDto>> GetActiveByLocationAsync(int locationId)
        {
            _logger.LogInformation("Fetching active operators for location {LocationId}", locationId);

            try
            {
                var ops = await _operatorRepository.Query()
                    .Where(o => o.LocationId == locationId && o.IsActive)
                    .ToListAsync();

                _logger.LogInformation("{Count} active operators retrieved for location {LocationId}", ops.Count, locationId);

                return _mapper.Map<List<OperatorResponseDto>>(ops);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching active operators for location {LocationId}", locationId);
                throw;
            }
        }
    }
}