using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;
using EcoPoints_version2.Models;
using EcoPoints_version2.Repositories;
using EcoPoints_version2.Services;
using Microsoft.EntityFrameworkCore;

public class PointRedemptionRuleService : IPointRedemptionRuleService
{
    private readonly IRepository<PointRedemptionRule> _ruleRepository;
    private readonly IRepository<Organization> _organizationRepository;
    private readonly IRepository<RedemptionRewardType> _rewardTypeRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<PointRedemptionRuleService> _logger;

    public PointRedemptionRuleService(
        IRepository<PointRedemptionRule> ruleRepository,
        IRepository<Organization> organizationRepository,
        IRepository<RedemptionRewardType> rewardTypeRepository,
        IMapper mapper,
        ILogger<PointRedemptionRuleService> logger)
    {
        _ruleRepository = ruleRepository;
        _organizationRepository = organizationRepository;
        _rewardTypeRepository = rewardTypeRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PointRedemptionRuleResponseDto> CreateAsync(CreatePointRedemptionRuleDto dto)
    {
        _logger.LogInformation("Creating PointRedemptionRule {Name} for organization {OrgId}", dto.Name, dto.OrganizationId);

        try
        {
            // Validate foreign keys
            var organizationExists = await _organizationRepository.Query().AnyAsync(o => o.Id == dto.OrganizationId);
            if (!organizationExists)
            {
                _logger.LogWarning("Organization {OrgId} not found", dto.OrganizationId);
                throw new ArgumentException("Organization does not exist");
            }

            var rewardTypeExists = await _rewardTypeRepository.Query().AnyAsync(r => r.Id == dto.RedemptionRewardTypeId);
            if (!rewardTypeExists)
            {
                _logger.LogWarning("RedemptionRewardType {RewardId} not found", dto.RedemptionRewardTypeId);
                throw new ArgumentException("RedemptionRewardType does not exist");
            }

            var rule = _mapper.Map<PointRedemptionRule>(dto);

            await _ruleRepository.AddAsync(rule);
            await _ruleRepository.SaveChangesAsync();

            _logger.LogInformation("PointRedemptionRule {Name} created with Id {Id}", rule.Name, rule.Id);

            return _mapper.Map<PointRedemptionRuleResponseDto>(rule);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating PointRedemptionRule {Name}", dto.Name);
            throw;
        }
    }

    public async Task<PointRedemptionRuleResponseDto?> UpdateAsync(int id, UpdatePointRedemptionRuleDto dto)
    {
        _logger.LogInformation("Updating PointRedemptionRule {Id}", id);

        try
        {
            var rule = await _ruleRepository.GetByIdAsync(id);
            if (rule == null)
            {
                _logger.LogWarning("PointRedemptionRule {Id} not found", id);
                return null;
            }

            // Validate foreign keys
            var organizationExists = await _organizationRepository.Query().AnyAsync(o => o.Id == dto.OrganizationId);
            if (!organizationExists)
            {
                _logger.LogWarning("Organization {OrgId} not found", dto.OrganizationId);
                throw new ArgumentException("Organization does not exist");
            }

            var rewardTypeExists = await _rewardTypeRepository.Query().AnyAsync(r => r.Id == dto.RedemptionRewardTypeId);
            if (!rewardTypeExists)
            {
                _logger.LogWarning("RedemptionRewardType {RewardId} not found", dto.RedemptionRewardTypeId);
                throw new ArgumentException("RedemptionRewardType does not exist");
            }

            _mapper.Map(dto, rule);
            _ruleRepository.Update(rule);
            await _ruleRepository.SaveChangesAsync();

            _logger.LogInformation("PointRedemptionRule {Id} updated successfully", id);

            return _mapper.Map<PointRedemptionRuleResponseDto>(rule);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating PointRedemptionRule {Id}", id);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _logger.LogInformation("Deleting PointRedemptionRule {Id}", id);

        try
        {
            var rule = await _ruleRepository.GetByIdAsync(id);
            if (rule == null)
            {
                _logger.LogWarning("PointRedemptionRule {Id} not found", id);
                return false;
            }

            _ruleRepository.Delete(rule);
            await _ruleRepository.SaveChangesAsync();

            _logger.LogInformation("PointRedemptionRule {Id} deleted", id);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting PointRedemptionRule {Id}", id);
            throw;
        }
    }

    public async Task<PointRedemptionRuleResponseDto?> GetByIdAsync(int id)
    {
        _logger.LogInformation("Fetching PointRedemptionRule {Id}", id);

        try
        {
            var rule = await _ruleRepository.GetByIdAsync(id);
            if (rule == null)
            {
                _logger.LogWarning("PointRedemptionRule {Id} not found", id);
                return null;
            }

            return _mapper.Map<PointRedemptionRuleResponseDto>(rule);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching PointRedemptionRule {Id}", id);
            throw;
        }
    }

    public async Task<List<PointRedemptionRuleResponseDto>> GetAllAsync()
    {
        _logger.LogInformation("Fetching all PointRedemptionRules");

        try
        {
            var rules = await _ruleRepository.ListAllAsync();
            return _mapper.Map<List<PointRedemptionRuleResponseDto>>(rules);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching all PointRedemptionRules");
            throw;
        }
    }

    public async Task<PagedResult<PointRedemptionRuleResponseDto>> GetPagedAsync(int page, int pageSize)
    {
        _logger.LogInformation("Fetching paged PointRedemptionRules page {Page}", page);

        try
        {
            var query = _ruleRepository.Query();

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var rules = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<PointRedemptionRuleResponseDto>
            {
                Items = _mapper.Map<List<PointRedemptionRuleResponseDto>>(rules),
                TotalCount = totalCount,
                TotalPages = totalPages
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching paged PointRedemptionRules");
            throw;
        }
    }

    public async Task<List<PointRedemptionRuleResponseDto>> GetByOrganizationAsync(int organizationId)
    {
        _logger.LogInformation("Fetching PointRedemptionRules for Organization {OrgId}", organizationId);

        var rules = await _ruleRepository.Query()
            .Where(x => x.OrganizationId == organizationId)
            .ToListAsync();

        return _mapper.Map<List<PointRedemptionRuleResponseDto>>(rules);
    }

    public async Task<List<PointRedemptionRuleResponseDto>> GetActiveByOrganizationAsync(int organizationId)
    {
        _logger.LogInformation("Fetching active PointRedemptionRules for Organization {OrgId}", organizationId);

        var rules = await _ruleRepository.Query()
            .Where(x => x.OrganizationId == organizationId && x.IsActive)
            .ToListAsync();

        return _mapper.Map<List<PointRedemptionRuleResponseDto>>(rules);
    }

    public async Task<List<PointRedemptionRuleResponseDto>> GetByRedemptionRewardTypeAsync(int rewardTypeId)
    {
        _logger.LogInformation("Fetching PointRedemptionRules for RewardType {RewardId}", rewardTypeId);

        var rules = await _ruleRepository.Query()
            .Where(x => x.RedemptionRewardTypeId == rewardTypeId)
            .ToListAsync();

        return _mapper.Map<List<PointRedemptionRuleResponseDto>>(rules);
    }

    public async Task<List<PointRedemptionRuleResponseDto>> GetActiveByRedemptionRewardTypeAsync(int rewardTypeId)
    {
        _logger.LogInformation("Fetching active PointRedemptionRules for RewardType {RewardId}", rewardTypeId);

        var rules = await _ruleRepository.Query()
            .Where(x => x.RedemptionRewardTypeId == rewardTypeId && x.IsActive)
            .ToListAsync();

        return _mapper.Map<List<PointRedemptionRuleResponseDto>>(rules);
    }
}