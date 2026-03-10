using EcoPoints_version2.Dtos;
using EcoPoints_version2.Models;
using EcoPoints_version2.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoPoints_version2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PointRedemptionRulesController : ControllerBase
    {
        private readonly IPointRedemptionRuleService _service;

        public PointRedemptionRulesController(IPointRedemptionRuleService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var rules = await _service.GetAllAsync();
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
                var rule = await _service.GetByIdAsync(id);
                if (rule == null)
                    return NotFound(ApiResponseExtensions.Fail("PointRedemptionRule not found"));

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
        public async Task<IActionResult> Create([FromBody] CreatePointRedemptionRuleDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation error"));

                var created = await _service.CreateAsync(dto);
                return Ok(ApiResponseExtensions.Success(created, "PointRedemptionRule created"));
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
        public async Task<IActionResult> Update(int id, [FromBody] UpdatePointRedemptionRuleDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation error"));

                var updated = await _service.UpdateAsync(id, dto);
                if (updated == null)
                    return NotFound(ApiResponseExtensions.Fail("PointRedemptionRule not found"));

                return Ok(ApiResponseExtensions.Success(updated, "PointRedemptionRule updated"));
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
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);
                if (!deleted)
                    return NotFound(ApiResponseExtensions.Fail("PointRedemptionRule not found"));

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

                var result = await _service.GetPagedAsync(page, pageSize);
                return Ok(ApiResponseExtensions.Success(result, "Paged data loaded"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("by-organization/{organizationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByOrganization(int organizationId)
        {
            var result = await _service.GetByOrganizationAsync(organizationId);
            if (!result.Any())
                return NotFound(ApiResponseExtensions.Fail("No rules found for this organization"));

            return Ok(ApiResponseExtensions.Success(result));
        }

        [HttpGet("active/by-organization/{organizationId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetActiveByOrganization(int organizationId)
        {
            var result = await _service.GetActiveByOrganizationAsync(organizationId);
            if (!result.Any())
                return NotFound(ApiResponseExtensions.Fail("No active rules found for this organization"));

            return Ok(ApiResponseExtensions.Success(result));
        }

        [HttpGet("by-reward-type/{rewardTypeId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByRewardType(int rewardTypeId)
        {
            var result = await _service.GetByRedemptionRewardTypeAsync(rewardTypeId);
            if (!result.Any())
                return NotFound(ApiResponseExtensions.Fail("No rules found for this reward type"));

            return Ok(ApiResponseExtensions.Success(result));
        }

        [HttpGet("active/by-reward-type/{rewardTypeId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetActiveByRewardType(int rewardTypeId)
        {
            var result = await _service.GetActiveByRedemptionRewardTypeAsync(rewardTypeId);
            if (!result.Any())
                return NotFound(ApiResponseExtensions.Fail("No active rules found for this reward type"));

            return Ok(ApiResponseExtensions.Success(result));
        }
    }
}