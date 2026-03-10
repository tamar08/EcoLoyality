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
    public class AccountsController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountsController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var account = await _accountService.GetByIdAsync(id);

                if (account == null)
                    return NotFound(ApiResponseExtensions.Fail("Account not found"));

                return Ok(ApiResponseExtensions.Success(account));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("by-user/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByUser(int userId)
        {
            try
            {
                var accounts = await _accountService.GetByUserIdAsync(userId);

                if (accounts == null || !accounts.Any())
                    return NotFound(ApiResponseExtensions.Fail("No accounts found for this user"));

                return Ok(ApiResponseExtensions.Success(accounts));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("{id}/balance")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetBalance(int id)
        {
            try
            {
                var balance = await _accountService.GetPointsBalanceAsync(id);

                return Ok(ApiResponseExtensions.Success(balance));
            }
            catch (ArgumentException)
            {
                return NotFound(ApiResponseExtensions.Fail("Account not found"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("user/{userId}/total-points")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTotalPointsByUser(int userId)
        {
            try
            {
                var total = await _accountService.GetTotalPointsBalanceByUserAsync(userId);

                return Ok(ApiResponseExtensions.Success(total));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpPut("{accountTypeId}/link-account/{userId}")]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> LinkUser(int userId, int accountTypeId)
        {
            try
            {
                var result = await _accountService.LinkAccountToUserAsync(userId, accountTypeId);

                if (result == null)
                    return NotFound(ApiResponseExtensions.Fail("Account not found"));

                return Ok(ApiResponseExtensions.Success(result, "Account linked to user"));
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

        [HttpPut("{accountId}/status/{statusId}")]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateStatus(int accountId, int statusId)
        {
            try
            {
                var updated = await _accountService.UpdateAccountStatusAsync(accountId, statusId);

                if (updated == null)
                    return NotFound(ApiResponseExtensions.Fail("Account not found"));

                return Ok(ApiResponseExtensions.Success(updated, "Account status updated"));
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

                var result = await _accountService.GetPagedAccountsAsync(page, pageSize);

                return Ok(ApiResponseExtensions.Success(result, "Paged data loaded"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }
    }
}