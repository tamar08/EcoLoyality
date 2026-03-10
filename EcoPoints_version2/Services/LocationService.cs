using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;
using EcoPoints_version2.Models;
using EcoPoints_version2.Repositories;
using EcoPoints_version2.Services;
using Microsoft.EntityFrameworkCore;

public class LocationService : ILocationService
{
    private readonly IRepository<Location> _locationRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<LocationService> _logger;
    private readonly IRepository<Organization> _organizationRepository;

    public LocationService(
        IRepository<Location> locationRepository,
        IRepository<Organization> organizationRepository,
        IMapper mapper,
        ILogger<LocationService> logger)
    {
        _locationRepository = locationRepository;
        _organizationRepository = organizationRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<LocationResponseDto> CreateAsync(CreateLocationDto dto)
    {
        _logger.LogInformation("Creating location {LocationName} for organization {OrgId}", dto.Name, dto.OrganizationId);

        try
        {
            var organization = await _organizationRepository.GetByIdAsync(dto.OrganizationId);

            if (organization == null)
            {
                _logger.LogWarning("Organization {OrgId} not found while creating location", dto.OrganizationId);
                throw new ArgumentException("Organization does not exist");
            }

            var location = _mapper.Map<Location>(dto);

            await _locationRepository.AddAsync(location);
            await _locationRepository.SaveChangesAsync();

            _logger.LogInformation("Location {LocationName} created with Id {Id}", location.Name, location.Id);

            return _mapper.Map<LocationResponseDto>(location);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating location {LocationName}", dto.Name);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _logger.LogInformation("Deleting location {Id}", id);

        try
        {
            var location = await _locationRepository.GetByIdAsync(id);

            if (location == null)
            {
                _logger.LogWarning("Location {Id} not found", id);
                return false;
            }

            _locationRepository.Delete(location);
            await _locationRepository.SaveChangesAsync();

            _logger.LogInformation("Location {Id} deleted successfully", id);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting location {Id}", id);
            throw;
        }
    }

    public async Task<List<LocationResponseDto>> GetAllAsync()
    {
        _logger.LogInformation("Fetching all locations");

        try
        {
            var locations = await _locationRepository.Query()
                .Include(l => l.Organization)
                .ToListAsync();

            _logger.LogInformation("{Count} locations retrieved", locations.Count);

            return _mapper.Map<List<LocationResponseDto>>(locations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving locations");
            throw;
        }
    }

    public async Task<LocationResponseDto?> GetByIdAsync(int id)
    {
        _logger.LogInformation("Fetching location {Id}", id);

        try
        {
            var location = await _locationRepository.Query()
                .Include(l => l.Organization)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (location == null)
            {
                _logger.LogWarning("Location {Id} not found", id);
                return null;
            }

            return _mapper.Map<LocationResponseDto>(location);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving location {Id}", id);
            throw;
        }
    }

    public async Task<LocationResponseDto?> UpdateAsync(int id, UpdateLocationDto dto)
    {
        _logger.LogInformation("Updating location {Id}", id);

        try
        {
            var location = await _locationRepository.GetByIdAsync(id);

            if (location == null)
            {
                _logger.LogWarning("Location {Id} not found", id);
                return null;
            }

            var organization = await _organizationRepository.GetByIdAsync(dto.OrganizationId);

            if (organization == null)
            {
                _logger.LogWarning("Organization {OrgId} not found while updating location", dto.OrganizationId);
                throw new ArgumentException("Organization does not exist");
            }

            _mapper.Map(dto, location);

            _locationRepository.Update(location);
            await _locationRepository.SaveChangesAsync();

            _logger.LogInformation("Location {Id} updated successfully", id);

            return _mapper.Map<LocationResponseDto>(location);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating location {Id}", id);
            throw;
        }
    }

    public async Task<PagedResult<LocationResponseDto>> GetPagedAsync(int page, int pageSize)
    {
        _logger.LogInformation("Fetching locations page {Page} size {PageSize}", page, pageSize);

        try
        {
            var query = _locationRepository.Query()
                .Include(l => l.Organization);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var locations = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<LocationResponseDto>
            {
                Items = _mapper.Map<List<LocationResponseDto>>(locations),
                TotalCount = totalCount,
                TotalPages = totalPages
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paged locations");
            throw;
        }
    }

    public async Task<PagedResult<LocationResponseDto>> GetByOrganizationPagedAsync(int organizationId, int page, int pageSize)
    {
        _logger.LogInformation("Fetching locations for organization {OrgId} page {Page}", organizationId, page);

        try
        {
            var query = _locationRepository.Query()
                .Include(l => l.Organization)
                .Where(x => x.OrganizationId == organizationId);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var locations = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<LocationResponseDto>
            {
                Items = _mapper.Map<List<LocationResponseDto>>(locations),
                TotalCount = totalCount,
                TotalPages = totalPages
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving organization locations {OrgId}", organizationId);
            throw;
        }
    }
}