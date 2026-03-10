using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;
using EcoPoints_version2.Models;
using EcoPoints_version2.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoPoints_version2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "ADMIN")]
    public class RedemptionRewardTypesController : ControllerBase
    {
        private readonly ILookupService<RedemptionRewardType> _service;

        public RedemptionRewardTypesController(ILookupService<RedemptionRewardType> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _service.GetAllAsync();
            return Ok(ApiResponseExtensions.Success(list));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound(ApiResponseExtensions.Fail("Not found"));

            return Ok(ApiResponseExtensions.Success(item));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateLookupDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return Ok(ApiResponseExtensions.Success(created, "Created successfully"));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateLookupDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            if (updated == null) return NotFound(ApiResponseExtensions.Fail("Not found"));

            return Ok(ApiResponseExtensions.Success(updated, "Updated successfully"));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound(ApiResponseExtensions.Fail("Not found or cannot delete"));

            return Ok(ApiResponseExtensions.Success(null, "Deleted successfully"));
        }
    }
}