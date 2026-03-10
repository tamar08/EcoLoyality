using EcoPoints_version2.Dtos;
using EcoPoints_version2.Models;
using EcoPoints_version2.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoPoints_version2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OperatorsController : ControllerBase
    {
        private readonly IOperatorService _operatorService;

        public OperatorsController(IOperatorService operatorService)
        {
            _operatorService = operatorService;
        }

        [HttpGet]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var operators = await _operatorService.GetAllAsync();
                return Ok(ApiResponseExtensions.Success(operators));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var op = await _operatorService.GetByIdAsync(id);
                if (op == null)
                    return NotFound(ApiResponseExtensions.Fail("Operator not found"));

                return Ok(ApiResponseExtensions.Success(op));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "ADMIN")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateOperatorDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation error"));

                var updated = await _operatorService.UpdateAsync(id, dto);
                if (updated == null)
                    return NotFound(ApiResponseExtensions.Fail("Operator not found"));

                return Ok(ApiResponseExtensions.Success(updated, "Operator updated"));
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
                var deleted = await _operatorService.DeleteAsync(id);
                if (!deleted)
                    return NotFound(ApiResponseExtensions.Fail("Operator not found"));

                return Ok(ApiResponseExtensions.Success(null, "Deleted"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("paged")]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPaged(int page = 1, int pageSize = 10)
        {
            try
            {
                if (page <= 0 || pageSize <= 0)
                    return BadRequest(ApiResponseExtensions.Fail("Invalid pagination parameters"));

                var result = await _operatorService.GetPagedAsync(page, pageSize);
                return Ok(ApiResponseExtensions.Success(result, "Paged data loaded"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("by-location/{locationId}")]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByLocation(int locationId)
        {
            try
            {
                var result = await _operatorService.GetByLocationAsync(locationId);
                if (result == null || !result.Any())
                    return NotFound(ApiResponseExtensions.Fail("No operators found for this location"));

                return Ok(ApiResponseExtensions.Success(result));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("active/by-location/{locationId}")]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetActiveByLocation(int locationId)
        {
            try
            {
                var result = await _operatorService.GetActiveByLocationAsync(locationId);
                if (result == null || !result.Any())
                    return NotFound(ApiResponseExtensions.Fail("No active operators found for this location"));

                return Ok(ApiResponseExtensions.Success(result));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }
    }
}