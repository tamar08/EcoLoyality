using EcoPoints_version2.Dtos;
using EcoPoints_version2.Models;
using EcoPoints_version2.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoPoints_version2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PointAccumulationRulesController : ControllerBase
    {
        private readonly IPointAccumulationRuleService _ruleService;

        public PointAccumulationRulesController(IPointAccumulationRuleService ruleService)
        {
            _ruleService = ruleService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var rules = await _ruleService.GetAllAsync();
                return Ok(ApiResponseExtensions.Success(rules));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var rule = await _ruleService.GetByIdAsync(id);

                if (rule == null)
                    return NotFound(ApiResponseExtensions.Fail("Point accumulation rule not found"));

                return Ok(ApiResponseExtensions.Success(rule));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpPost]
        [Authorize(Roles = "ADMIN")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreatePointAccumulationRuleDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation error"));

                var created = await _ruleService.CreateAsync(dto);
                return Ok(ApiResponseExtensions.Success(created, "Point accumulation rule created"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseExtensions.Fail(ex.Message));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "ADMIN")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePointAccumulationRuleDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation error"));

                var updated = await _ruleService.UpdateAsync(id, dto);

                if (updated == null)
                    return NotFound(ApiResponseExtensions.Fail("Point accumulation rule not found"));

                return Ok(ApiResponseExtensions.Success(updated, "Point accumulation rule updated"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseExtensions.Fail(ex.Message));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _ruleService.DeleteAsync(id);

                if (!deleted)
                    return NotFound(ApiResponseExtensions.Fail("Point accumulation rule not found"));

                return Ok(ApiResponseExtensions.Success(null, "Deleted"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("paged")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPaged(int page = 1, int pageSize = 10)
        {
            try
            {
                if (page <= 0 || pageSize <= 0)
                    return BadRequest(ApiResponseExtensions.Fail("Invalid pagination parameters"));

                var result = await _ruleService.GetPagedAsync(page, pageSize);
                return Ok(ApiResponseExtensions.Success(result, "Paged data loaded"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("by-organization/{organizationId}")]
        [Authorize(Roles = "ADMIN")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByOrganization(int organizationId)
        {
            try
            {
                var rules = await _ruleService.GetByOrganizationAsync(organizationId);

                if (rules == null || !rules.Any())
                    return NotFound(ApiResponseExtensions.Fail("No rules found for this organization"));

                return Ok(ApiResponseExtensions.Success(rules));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("active/by-organization/{organizationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetActiveByOrganization(int organizationId)
        {
            try
            {
                var rules = await _ruleService.GetActiveByOrganizationAsync(organizationId);

                if (rules == null || !rules.Any())
                    return NotFound(ApiResponseExtensions.Fail("No active rules found for this organization"));

                return Ok(ApiResponseExtensions.Success(rules));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("by-unit-type/{unitTypeId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]

        public async Task<IActionResult> GetByUnitType(int unitTypeId)
        {
            if (unitTypeId <= 0)
                return BadRequest(ApiResponseExtensions.Fail("Invalid accumulation unit type ID"));

            try
            {
                var rules = await _ruleService.GetByUnitTypeAsync(unitTypeId);
                if (rules == null || !rules.Any())
                    return NotFound(ApiResponseExtensions.Fail("No rules found for this unit type"));

                return Ok(ApiResponseExtensions.Success(rules));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("active/by-unit-type/{unitTypeId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetActiveByUnitType(int unitTypeId)
        {
            if (unitTypeId <= 0)
                return BadRequest(ApiResponseExtensions.Fail("Invalid accumulation unit type ID"));

            try
            {
                var rules = await _ruleService.GetActiveByUnitTypeAsync(unitTypeId);
                if (rules == null || !rules.Any())
                    return NotFound(ApiResponseExtensions.Fail("No active rules found for this unit type"));

                return Ok(ApiResponseExtensions.Success(rules));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

    }
}