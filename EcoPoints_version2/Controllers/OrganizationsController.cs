using EcoPoints_version2.Dtos;
using EcoPoints_version2.Models;
using EcoPoints_version2.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoPoints_version2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrganizationsController : ControllerBase
    {
        private readonly IOrganizationService _organizationService;

        public OrganizationsController(IOrganizationService organizationService)
        {
            _organizationService = organizationService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var organizations = await _organizationService.GetAllAsync();
                return Ok(ApiResponseExtensions.Success(organizations));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var org = await _organizationService.GetByIdAsync(id);

                if (org == null)
                    return NotFound(ApiResponseExtensions.Fail("Organization not found"));

                return Ok(ApiResponseExtensions.Success(org));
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
        public async Task<IActionResult> Create([FromBody] CreateOrganizationDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation error"));

                var created = await _organizationService.CreateAsync(dto);

                return Ok(ApiResponseExtensions.Success(created, "Organization created"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "ADMIN")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateOrganizationDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation error"));

                var updated = await _organizationService.UpdateAsync(id, dto);

                if (updated == null)
                    return NotFound(ApiResponseExtensions.Fail("Organization not found"));

                return Ok(ApiResponseExtensions.Success(updated, "Organization updated"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "ADMIN")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _organizationService.DeleteAsync(id);

                if (!deleted)
                    return NotFound(ApiResponseExtensions.Fail("Organization not found"));

                return Ok(ApiResponseExtensions.Success(null, "Deleted"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("by-name/{name}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByName(string name)
        {
            try
            {
                var result = await _organizationService.GetByNameAsync(name);

                if (result == null || !result.Any())
                    return NotFound(ApiResponseExtensions.Fail("No organizations found"));

                return Ok(ApiResponseExtensions.Success(result));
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

                var result = await _organizationService.GetPagedAsync(page, pageSize);

                return Ok(ApiResponseExtensions.Success(result, "Paged data loaded"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }
    }
}