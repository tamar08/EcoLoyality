using EcoPoints_version2.Dtos;
using EcoPoints_version2.Models;
using EcoPoints_version2.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoPoints_version2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                return Ok(ApiResponseExtensions.Success(users));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var user = await _userService.GetByIdAsync(id);
                if (user == null)
                    return NotFound(ApiResponseExtensions.Fail("User not found"));

                return Ok(ApiResponseExtensions.Success(user));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("personal-number/{personalNumber}")]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByPersonalNumber(string personalNumber)
        {
            try
            {
                var user = await _userService.GetByPersonalNumberAsync(personalNumber);
                if (user == null)
                    return NotFound(ApiResponseExtensions.Fail("User not found"));

                return Ok(ApiResponseExtensions.Success(user));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateProfile(int id, [FromBody] UpdateUserProfileDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation error"));

                var updated = await _userService.UpdateProfileAsync(id, dto);
                if (updated == null)
                    return NotFound(ApiResponseExtensions.Fail("User not found"));

                return Ok(ApiResponseExtensions.Success(updated, "Profile updated"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpPost("{id}/activate")]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Activate(int id)
        {
            try
            {
                var result = await _userService.ActivateUserAsync(id);
                if (!result)
                    return NotFound(ApiResponseExtensions.Fail("User not found or cannot be activated"));

                return Ok(ApiResponseExtensions.Success(null, "User activated"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpPost("{id}/block")]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Block(int id)
        {
            try
            {
                var result = await _userService.BlockUserAsync(id);
                if (!result)
                    return NotFound(ApiResponseExtensions.Fail("User not found or cannot be blocked"));

                return Ok(ApiResponseExtensions.Success(null, "User blocked"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpPost("{id}/suspend")]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Suspend(int id)
        {
            try
            {
                var result = await _userService.SuspendUserAsync(id);
                if (!result)
                    return NotFound(ApiResponseExtensions.Fail("User not found or cannot be suspended"));

                return Ok(ApiResponseExtensions.Success(null, "User suspended"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpPost("{id}/close")]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Close(int id)
        {
            try
            {
                var result = await _userService.CloseUserAsync(id);
                if (!result)
                    return NotFound(ApiResponseExtensions.Fail("User not found or already closed"));

                return Ok(ApiResponseExtensions.Success(null, "User closed"));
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

                var result = await _userService.GetPagedUsersAsync(page, pageSize);
                return Ok(ApiResponseExtensions.Success(result, "Paged data loaded"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }
    }
}