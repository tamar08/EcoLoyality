using EcoPoints_version2.Models;
using EcoPoints_version2.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EcoPoints_version2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CardsController : ControllerBase
    {
        private readonly ICardService _cardService;

        public CardsController(ICardService cardService)
        {
            _cardService = cardService;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var card = await _cardService.GetByIdAsync(id);
                if (card == null)
                    return NotFound(ApiResponseExtensions.Fail("Card not found"));

                return Ok(ApiResponseExtensions.Success(card));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("by-number/{cardNumber}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByCardNumber(string cardNumber)
        {
            try
            {
                var card = await _cardService.GetByCardNumberAsync(cardNumber);
                if (card == null)
                    return NotFound(ApiResponseExtensions.Fail("Card not found"));

                return Ok(ApiResponseExtensions.Success(card));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("account/{accountId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetByAccountId(int accountId)
        {
            try
            {
                var cards = await _cardService.GetByAccountIdAsync(accountId);
                return Ok(ApiResponseExtensions.Success(cards));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("user/{userId}/active")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetActiveCardsByUser(int userId)
        {
            try
            {
                var cards = await _cardService.GetActiveCardsByUserAsync(userId);
                return Ok(ApiResponseExtensions.Success(cards));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpPost("link")]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> LinkCardToAccount([FromQuery] int cardId, [FromQuery] int accountId)
        {
            try
            {
                var linkedCard = await _cardService.LinkCardToAccountAsync(cardId, accountId);
                if (linkedCard == null)
                    return NotFound(ApiResponseExtensions.Fail("Card or Account not found"));

                return Ok(ApiResponseExtensions.Success(linkedCard, "Card linked successfully"));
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

        [HttpPut("{cardId}/status/{statusId}")]
        [Authorize(Roles = "ADMIN,OPERATOR")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateStatus(int cardId, int statusId)
        {
            try
            {
                var updatedCard = await _cardService.UpdateCardStatusAsync(cardId, statusId);
                if (updatedCard == null)
                    return NotFound(ApiResponseExtensions.Fail("Card not found"));

                return Ok(ApiResponseExtensions.Success(updatedCard, "Card status updated"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }


        [HttpGet("barcode/generate")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GenerateBarcode([FromQuery] int userId, [FromQuery] int accountId, [FromQuery] int cardId)
        {
            try
            {
                var barcode = await _cardService.GenerateCardBarcodeAsync(userId, accountId, cardId);
                return Ok(ApiResponseExtensions.Success(barcode, "Barcode generated"));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }

        [HttpGet("barcode/decode")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DecodeBarcode([FromQuery] string barcode)
        {
            try
            {
                var data = await _cardService.DecodeCardBarcodeAsync(barcode);
                if (data == null)
                    return BadRequest(ApiResponseExtensions.Fail("Invalid barcode"));

                return Ok(ApiResponseExtensions.Success(data));
            }
            catch
            {
                return StatusCode(500, ApiResponseExtensions.Fail("Server error occurred"));
            }
        }
    }
}