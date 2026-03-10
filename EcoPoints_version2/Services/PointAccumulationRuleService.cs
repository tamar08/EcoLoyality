using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;
using EcoPoints_version2.Models;
using EcoPoints_version2.Repositories;
using EcoPoints_version2.Services;
using Microsoft.EntityFrameworkCore;

public class PointAccumulationRuleService : IPointAccumulationRuleService
{
    private readonly IRepository<PointAccumulationRule> _ruleRepository;
    private readonly IRepository<Organization> _organizationRepository;
    private readonly IRepository<AccumulationUnitType> _unitTypeRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<PointAccumulationRuleService> _logger;

    public PointAccumulationRuleService(
        IRepository<PointAccumulationRule> ruleRepository,
        IRepository<Organization> organizationRepository,
        IRepository<AccumulationUnitType> unitTypeRepository,
        IMapper mapper,
        ILogger<PointAccumulationRuleService> logger)
    {
        _ruleRepository = ruleRepository;
        _organizationRepository = organizationRepository;
        _unitTypeRepository = unitTypeRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PointAccumulationRuleResponseDto> CreateAsync(CreatePointAccumulationRuleDto dto)
    {
        _logger.LogInformation("Creating PointAccumulationRule {Name} for Organization {OrgId}", dto.Name, dto.OrganizationId);

        // Validate foreign keys
        var organizationExists = await _organizationRepository.Query().AnyAsync(o => o.Id == dto.OrganizationId);
        if (!organizationExists)
        {
            _logger.LogWarning("Organization {OrgId} not found", dto.OrganizationId);
            throw new ArgumentException("Organization does not exist");
        }

        var unitTypeExists = await _unitTypeRepository.Query().AnyAsync(u => u.Id == dto.AccumulationUnitTypeId);
        if (!unitTypeExists)
        {
            _logger.LogWarning("AccumulationUnitType {UnitId} not found", dto.AccumulationUnitTypeId);
            throw new ArgumentException("AccumulationUnitType does not exist");
        }

        var rule = _mapper.Map<PointAccumulationRule>(dto);

        await _ruleRepository.AddAsync(rule);
        await _ruleRepository.SaveChangesAsync();

        _logger.LogInformation("PointAccumulationRule {Name} created with Id {Id}", rule.Name, rule.Id);

        return _mapper.Map<PointAccumulationRuleResponseDto>(rule);
    }

    public async Task<PointAccumulationRuleResponseDto?> UpdateAsync(int id, UpdatePointAccumulationRuleDto dto)
    {
        _logger.LogInformation("Updating PointAccumulationRule {Id}", id);

        var rule = await _ruleRepository.GetByIdAsync(id);
        if (rule == null)
        {
            _logger.LogWarning("PointAccumulationRule {Id} not found", id);
            return null;
        }

        var organizationExists = await _organizationRepository.Query().AnyAsync(o => o.Id == dto.OrganizationId);
        if (!organizationExists)
            throw new ArgumentException("Organization does not exist");

        var unitTypeExists = await _unitTypeRepository.Query().AnyAsync(u => u.Id == dto.AccumulationUnitTypeId);
        if (!unitTypeExists)
            throw new ArgumentException("AccumulationUnitType does not exist");

        _mapper.Map(dto, rule);
        _ruleRepository.Update(rule);
        await _ruleRepository.SaveChangesAsync();

        _logger.LogInformation("PointAccumulationRule {Id} updated", id);
        return _mapper.Map<PointAccumulationRuleResponseDto>(rule);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        _logger.LogInformation("Deleting PointAccumulationRule {Id}", id);

        var rule = await _ruleRepository.GetByIdAsync(id);
        if (rule == null)
        {
            _logger.LogWarning("PointAccumulationRule {Id} not found", id);
            return false;
        }

        _ruleRepository.Delete(rule);
        await _ruleRepository.SaveChangesAsync();

        _logger.LogInformation("PointAccumulationRule {Id} deleted", id);
        return true;
    }

    public async Task<PointAccumulationRuleResponseDto?> GetByIdAsync(int id)
    {
        var rule = await _ruleRepository.GetByIdAsync(id);
        if (rule == null)
            return null;

        return _mapper.Map<PointAccumulationRuleResponseDto>(rule);
    }

    public async Task<List<PointAccumulationRuleResponseDto>> GetAllAsync()
    {
        var rules = await _ruleRepository.ListAllAsync();
        return _mapper.Map<List<PointAccumulationRuleResponseDto>>(rules);
    }

    public async Task<PagedResult<PointAccumulationRuleResponseDto>> GetPagedAsync(int page, int pageSize)
    {
        var query = _ruleRepository.Query();
        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var rules = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<PointAccumulationRuleResponseDto>
        {
            Items = _mapper.Map<List<PointAccumulationRuleResponseDto>>(rules),
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<List<PointAccumulationRuleResponseDto>> GetByOrganizationAsync(int organizationId)
    {
        var rules = await _ruleRepository.Query()
            .Where(r => r.OrganizationId == organizationId)
            .ToListAsync();

        return _mapper.Map<List<PointAccumulationRuleResponseDto>>(rules);
    }

    public async Task<List<PointAccumulationRuleResponseDto>> GetActiveByOrganizationAsync(int organizationId)
    {
        var rules = await _ruleRepository.Query()
            .Where(r => r.OrganizationId == organizationId && r.IsActive)
            .ToListAsync();

        return _mapper.Map<List<PointAccumulationRuleResponseDto>>(rules);
    }

    public async Task<List<PointAccumulationRuleResponseDto>> GetByUnitTypeAsync(int accumulationUnitTypeId)
    {
        var rules = await _ruleRepository.Query()
            .Where(r => r.AccumulationUnitTypeId == accumulationUnitTypeId)
            .ToListAsync();

        return _mapper.Map<List<PointAccumulationRuleResponseDto>>(rules);
    }

    public async Task<List<PointAccumulationRuleResponseDto>> GetActiveByUnitTypeAsync(int accumulationUnitTypeId)
    {
        var rules = await _ruleRepository.Query()
            .Where(r => r.AccumulationUnitTypeId == accumulationUnitTypeId && r.IsActive)
            .ToListAsync();

        return _mapper.Map<List<PointAccumulationRuleResponseDto>>(rules);
    }
}