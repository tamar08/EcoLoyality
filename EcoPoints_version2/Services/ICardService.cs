using EcoPoints_version2.Dtos;

namespace EcoPoints_version2.Services
{
    public interface ICardService
    {
        Task<CardResponseDto?> GetByIdAsync(int cardId);
        Task<CardResponseDto?> GetByCardNumberAsync(string cardNumber);
        Task<List<CardResponseDto>> GetByAccountIdAsync(int accountId);
        Task<List<CardResponseDto>> GetActiveCardsByUserAsync(int userId);

        Task<CardResponseDto?> LinkCardToAccountAsync(int cardId, int accountId);

        Task<CardResponseDto?> UpdateCardStatusAsync(int cardId, int statusId);
        Task<string> GenerateCardBarcodeAsync(int userId, int accountId, int cardId);
        Task<BarcodeDataDto> DecodeCardBarcodeAsync(string barcode);
    }
}