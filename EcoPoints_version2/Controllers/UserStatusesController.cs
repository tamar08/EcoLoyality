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
    public class UserStatusesController : ControllerBase
    {
        private readonly ILookupService<UserStatus> _service;

        public UserStatusesController(ILookupService<UserStatus> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();
            return Ok(ApiResponseExtensions.Success(data));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetByIdAsync(id);

            if (data == null)
                return NotFound(ApiResponseExtensions.Fail("Not found"));

            return Ok(ApiResponseExtensions.Success(data));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateLookupDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return Ok(ApiResponseExtensions.Success(created, "Created"));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateLookupDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);

            if (updated == null)
                return NotFound(ApiResponseExtensions.Fail("Not found"));

            return Ok(ApiResponseExtensions.Success(updated, "Updated"));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);

            if (!deleted)
                return NotFound(ApiResponseExtensions.Fail("Not found"));

            return Ok(ApiResponseExtensions.Success(null, "Deleted"));
        }
    }
}