using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;
using EcoPoints_version2.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EcoPoints_version2.Services
{
    public class CardService : ICardService
    {
        private readonly IRepository<Card> _cardRepository;
        private readonly IRepository<Account> _accountRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<CardService> _logger;

        public CardService(
            IRepository<Card> cardRepository,
            IRepository<Account> accountRepository,
            IMapper mapper,
            ILogger<CardService> logger)
        {
            _cardRepository = cardRepository;
            _accountRepository = accountRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<CardResponseDto?> GetByIdAsync(int cardId)
        {
            _logger.LogInformation("Fetching card {CardId}", cardId);

            try
            {
                var card = await _cardRepository
                    .Query()
                    .Include(c => c.Status)
                    .FirstOrDefaultAsync(c => c.Id == cardId);

                if (card == null)
                {
                    _logger.LogWarning("Card {CardId} not found", cardId);
                    return null;
                }

                return _mapper.Map<CardResponseDto>(card);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving card {CardId}", cardId);
                throw;
            }
        }

        public async Task<CardResponseDto?> GetByCardNumberAsync(string cardNumber)
        {
            _logger.LogInformation("Fetching card by number {CardNumber}", cardNumber);

            try
            {
                var card = await _cardRepository
                    .Query()
                    .Include(c => c.Status)
                    .FirstOrDefaultAsync(c => c.CardNumber == cardNumber);

                if (card == null)
                {
                    _logger.LogWarning("Card {CardNumber} not found", cardNumber);
                    return null;
                }

                return _mapper.Map<CardResponseDto>(card);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving card {CardNumber}", cardNumber);
                throw;
            }
        }

        public async Task<List<CardResponseDto>> GetByAccountIdAsync(int accountId)
        {
            _logger.LogInformation("Fetching cards for account {AccountId}", accountId);

            try
            {
                var cards = await _cardRepository
                    .Query()
                    .Include(c => c.Status)
                    .Where(c => c.AccountId == accountId)
                    .ToListAsync();

                return _mapper.Map<List<CardResponseDto>>(cards);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving cards for account {AccountId}", accountId);
                throw;
            }
        }

        public async Task<List<CardResponseDto>> GetActiveCardsByUserAsync(int userId)
        {
            _logger.LogInformation("Fetching active cards for user {UserId}", userId);

            try
            {
                var cards = await _cardRepository
                    .Query()
                    .Include(c => c.Account)
                    .Include(c => c.Status)
                    .Where(c => c.Account.UserId == userId && c.CardStatusId == 1)
                    .ToListAsync();

                return _mapper.Map<List<CardResponseDto>>(cards);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving active cards for user {UserId}", userId);
                throw;
            }
        }

        public async Task<CardResponseDto?> LinkCardToAccountAsync(int cardId, int accountId)
        {
            _logger.LogInformation("Linking card {CardId} to account {AccountId}", cardId, accountId);

            try
            {
                var card = await _cardRepository
                .Query()
                .Include(c => c.Status)
                .FirstOrDefaultAsync(c => c.Id == cardId);

                if (card == null)
                {
                    _logger.LogWarning("Card {CardId} not found", cardId);
                    return null;
                }

                var account = await _accountRepository.GetByIdAsync(accountId);
                if (account == null)
                {
                    _logger.LogWarning("Account {AccountId} not found", accountId);
                    throw new ArgumentException("Account does not exist");
                }

                card.AccountId = accountId;
                card.ModifiedAt = DateTime.UtcNow;
                card.IssuedAt = DateTime.UtcNow;

                _cardRepository.Update(card);
                await _cardRepository.SaveChangesAsync();

                _logger.LogInformation("Card {CardId} successfully linked to account {AccountId}", cardId, accountId);

                return _mapper.Map<CardResponseDto>(card);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error linking card {CardId} to account {AccountId}", cardId, accountId);
                throw;
            }
        }

        public async Task<CardResponseDto?> UpdateCardStatusAsync(int cardId, int statusId)
        {
            _logger.LogInformation("Updating card {CardId} status to {StatusId}", cardId, statusId);

            try
            {
                var card = await _cardRepository
                .Query()
                .Include(c => c.Status)
                .FirstOrDefaultAsync(c => c.Id == cardId);

                if (card == null)
                {
                    _logger.LogWarning("Card {CardId} not found", cardId);
                    return null;
                }

                card.CardStatusId = statusId;
                card.ModifiedAt = DateTime.UtcNow;

                _cardRepository.Update(card);
                await _cardRepository.SaveChangesAsync();

                _logger.LogInformation("Card {CardId} status updated", cardId);

                return _mapper.Map<CardResponseDto>(card);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating card status {CardId}", cardId);
                throw;
            }
        }

        public Task<string> GenerateCardBarcodeAsync(int userId, int accountId, int cardId)
        {
            _logger.LogInformation("Generating barcode for card {CardId}", cardId);

            try
            {
                var payload = $"{userId}|{accountId}|{cardId}";

                var encoded = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(payload))
                    .Replace("=", "");

                int checksum = encoded.Sum(c => (int)c) % 10;

                var barcode = $"ECO-{encoded}-{checksum}";

                return Task.FromResult(barcode);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating barcode for card {CardId}", cardId);
                throw;
            }
        }

        public Task<BarcodeDataDto> DecodeCardBarcodeAsync(string barcode)
        {
            _logger.LogInformation("Decoding barcode {Barcode}", barcode);

            try
            {
                if (string.IsNullOrWhiteSpace(barcode) || !barcode.StartsWith("ECO-"))
                    throw new ArgumentException("Invalid barcode format");

                var parts = barcode.Split('-');

                if (parts.Length != 3)
                    throw new ArgumentException("Invalid barcode structure");

                var encoded = parts[1];
                var providedChecksum = int.Parse(parts[2]);

                int calculatedChecksum = encoded.Sum(c => (int)c) % 10;

                if (providedChecksum != calculatedChecksum)
                    throw new ArgumentException("Barcode checksum invalid");

                // Ensure padding for Base64
                encoded = encoded.PadRight(encoded.Length + (4 - encoded.Length % 4) % 4, '=');

                var decodedBytes = Convert.FromBase64String(encoded);
                var payload = System.Text.Encoding.UTF8.GetString(decodedBytes);

                var values = payload.Split('|');

                if (values.Length != 3)
                    throw new ArgumentException("Invalid payload");

                var dto = new BarcodeDataDto
                {
                    UserId = int.Parse(values[0]),
                    AccountId = int.Parse(values[1]),
                    CardId = int.Parse(values[2])
                };

                return Task.FromResult(dto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error decoding barcode {Barcode}", barcode);
                throw new ArgumentException("Invalid barcode");
            }
        }
    }
}