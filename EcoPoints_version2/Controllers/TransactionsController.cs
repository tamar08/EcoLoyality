using EcoPoints_version2.Dtos;
using EcoPoints_version2.Models;
using EcoPoints_version2.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoPoints_version2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionsController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var transactions = await _transactionService.GetPagedTransactionsAsync(1, int.MaxValue);
                return Ok(ApiResponseExtensions.Success(transactions.Items));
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
                var transaction = await _transactionService.GetByIdAsync(id);
                if (transaction == null)
                    return NotFound(ApiResponseExtensions.Fail("Transaction not found"));

                return Ok(ApiResponseExtensions.Success(transaction));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpPost]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] CreateTransactionDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponseExtensions.Fail("Validation error"));

                var created = await _transactionService.CreateTransactionAsync(dto);
                return Ok(ApiResponseExtensions.Success(created, "Transaction created"));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponseExtensions.Fail($"Server error: {ex.Message}"));
            }
        }

        [HttpGet("user/{userId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByUser(int userId)
        {
            try
            {
                var transactions = await _transactionService.GetByUserAsync(userId);
                return Ok(ApiResponseExtensions.Success(transactions));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("account/{accountId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByAccount(int accountId)
        {
            try
            {
                var transactions = await _transactionService.GetByAccountAsync(accountId);
                return Ok(ApiResponseExtensions.Success(transactions));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("card/{cardId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByCard(int cardId)
        {
            try
            {
                var transactions = await _transactionService.GetByCardAsync(cardId);
                return Ok(ApiResponseExtensions.Success(transactions));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("filter")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Filter(
            [FromQuery] int? userId,
            [FromQuery] int? accountId,
            [FromQuery] int? cardId,
            [FromQuery] int? transactionTypeId,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            try
            {
                var transactions = await _transactionService.FilterTransactionsAsync(userId, accountId, cardId, null, transactionTypeId, startDate, endDate);
                return Ok(ApiResponseExtensions.Success(transactions));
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

                var result = await _transactionService.GetPagedTransactionsAsync(page, pageSize);
                return Ok(ApiResponseExtensions.Success(result, "Paged transactions loaded"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("user/{userId}/points")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetPointsBalance(int userId)
        {
            try
            {
                var balance = await _transactionService.GetPointsBalanceAsync(userId);
                return Ok(ApiResponseExtensions.Success(balance));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }
        [HttpGet("user/{userId}/points/accumulated")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTotalPointsAccumulated(int userId)
        {
            try
            {
                var total = await _transactionService.GetTotalPointsAccumulatedAsync(userId);
                return Ok(ApiResponseExtensions.Success(total));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("user/{userId}/points/used")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTotalPointsUsed(int userId)
        {
            try
            {
                var totalUsed = await _transactionService.GetTotalPointsUsedAsync(userId);
                return Ok(ApiResponseExtensions.Success(totalUsed));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }



        [HttpGet("user/{userId}/eco-impact")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetEcoImpact(int userId)
        {
            try
            {
                var impact = await _transactionService.CalculateEcoImpactAsync(userId);
                return Ok(ApiResponseExtensions.Success(impact));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }
    }
}