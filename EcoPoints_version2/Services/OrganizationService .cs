using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;
using EcoPoints_version2.Models;
using EcoPoints_version2.Repositories;
using EcoPoints_version2.Services;
using Microsoft.EntityFrameworkCore;

public class OrganizationService : IOrganizationService
{
    private readonly IRepository<Organization> _organizationRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<OrganizationService> _logger;

    public OrganizationService(
        IRepository<Organization> organizationRepository,
        IMapper mapper,
        ILogger<OrganizationService> logger)
    {
        _organizationRepository = organizationRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<OrganizationResponseDto> CreateAsync(CreateOrganizationDto dto)
    {
        _logger.LogInformation("Starting creation of organization {OrgName}", dto.OrgNameEN);

        try
        {
            var organization = _mapper.Map<Organization>(dto);
            organization.CreatedAt = DateTime.UtcNow;

            await _organizationRepository.AddAsync(organization);
            await _organizationRepository.SaveChangesAsync();

            _logger.LogInformation("Organization {OrgName} created successfully with Id {Id}",
                dto.OrgNameEN, organization.Id);

            return _mapper.Map<OrganizationResponseDto>(organization);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating organization {OrgName}", dto.OrgNameEN);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _logger.LogInformation("Attempting to delete organization with Id {Id}", id);

        try
        {
            var org = await _organizationRepository.GetByIdAsync(id);

            if (org == null)
            {
                _logger.LogWarning("Delete failed. Organization with Id {Id} not found", id);
                return false;
            }

            _organizationRepository.Delete(org);
            await _organizationRepository.SaveChangesAsync();

            _logger.LogInformation("Organization with Id {Id} deleted successfully", id);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting organization with Id {Id}", id);
            throw;
        }
    }

    public async Task<List<OrganizationResponseDto>> GetAllAsync()
    {
        _logger.LogInformation("Fetching all organizations");

        try
        {
            var orgs = await _organizationRepository.ListAllAsync();

            _logger.LogInformation("Retrieved {Count} organizations", orgs.Count);

            return _mapper.Map<List<OrganizationResponseDto>>(orgs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching all organizations");
            throw;
        }
    }

    public async Task<OrganizationResponseDto?> GetByIdAsync(int id)
    {
        _logger.LogInformation("Fetching organization with Id {Id}", id);

        try
        {
            var org = await _organizationRepository.GetByIdAsync(id);

            if (org == null)
            {
                _logger.LogWarning("Organization with Id {Id} not found", id);
                return null;
            }

            _logger.LogInformation("Organization {Id} retrieved successfully", id);

            return _mapper.Map<OrganizationResponseDto>(org);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching organization with Id {Id}", id);
            throw;
        }
    }

    public async Task<List<OrganizationResponseDto>> GetByNameAsync(string name)
    {
        _logger.LogInformation("Searching organizations by name {Name}", name);

        try
        {
            var orgs = await _organizationRepository.Query()
                .Where(x => x.OrgNameEN.Contains(name) || x.OrgNameGE.Contains(name))
                .ToListAsync();

            _logger.LogInformation("{Count} organizations found for name {Name}", orgs.Count, name);

            return _mapper.Map<List<OrganizationResponseDto>>(orgs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching organizations by name {Name}", name);
            throw;
        }
    }

    public async Task<OrganizationResponseDto?> UpdateAsync(int id, UpdateOrganizationDto dto)
    {
        _logger.LogInformation("Updating organization with Id {Id}", id);

        try
        {
            var org = await _organizationRepository.GetByIdAsync(id);

            if (org == null)
            {
                _logger.LogWarning("Update failed. Organization with Id {Id} not found", id);
                return null;
            }

            _mapper.Map(dto, org);

            _organizationRepository.Update(org);
            await _organizationRepository.SaveChangesAsync();

            _logger.LogInformation("Organization with Id {Id} updated successfully", id);

            return _mapper.Map<OrganizationResponseDto>(org);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating organization with Id {Id}", id);
            throw;
        }
    }

    public async Task<PagedResult<OrganizationResponseDto>> GetPagedAsync(int page, int pageSize)
    {
        _logger.LogInformation("Fetching organizations page {Page} with page size {PageSize}", page, pageSize);

        try
        {
            var query = _organizationRepository.Query();

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var organizations = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            _logger.LogInformation("Page {Page} returned {Count} organizations", page, organizations.Count);

            return new PagedResult<OrganizationResponseDto>
            {
                Items = _mapper.Map<List<OrganizationResponseDto>>(organizations),
                TotalCount = totalCount,
                TotalPages = totalPages
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paginated organizations");
            throw;
        }
    }
}