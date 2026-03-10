using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;
using EcoPoints_version2.Models;
using EcoPoints_version2.Repositories;
using EcoPoints_version2.Services;
using Microsoft.EntityFrameworkCore;

public class TransactionService : ITransactionService
{
    private readonly IRepository<PointTransaction> _transactionRepository;
    private readonly IRepository<Account> _accountRepository;
    private readonly IRepository<Card> _cardRepository;
    private readonly IRepository<PointAccumulationRule> _accumulationRuleRepository;
    private readonly IRepository<PointRedemptionRule> _redemptionRuleRepository;
    private readonly IRepository<Operator> _operatorRepository;
    private readonly IRepository<Location> _locationRepository;

    private readonly IMapper _mapper;
    private readonly ILogger<TransactionService> _logger;

    public TransactionService(
    IRepository<PointTransaction> transactionRepository,
    IRepository<Account> accountRepository,
    IRepository<Card> cardRepository,
    IRepository<PointAccumulationRule> accumulationRuleRepository,
    IRepository<PointRedemptionRule> redemptionRuleRepository,
    IRepository<Operator> operatorRepository,
    IRepository<Location> locationRepository,
    IMapper mapper,
    ILogger<TransactionService> logger)
    {
        _transactionRepository = transactionRepository ?? throw new ArgumentNullException(nameof(transactionRepository));
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _cardRepository = cardRepository ?? throw new ArgumentNullException(nameof(cardRepository));
        _accumulationRuleRepository = accumulationRuleRepository ?? throw new ArgumentNullException(nameof(accumulationRuleRepository));
        _redemptionRuleRepository = redemptionRuleRepository ?? throw new ArgumentNullException(nameof(redemptionRuleRepository));
        _operatorRepository = operatorRepository ?? throw new ArgumentNullException(nameof(operatorRepository));
        _locationRepository = locationRepository ?? throw new ArgumentNullException(nameof(locationRepository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<PointTransactionResponseDto> CreateTransactionAsync(CreateTransactionDto dto)
    {
        _logger.LogInformation(
            "Creating transaction for AccountId={AccountId}, CardId={CardId}, Points={Points}",
            dto.AccountId, dto.CardId, dto.Points);

        try
        {
            // 1️⃣ Validate Account
            var account = await _accountRepository.GetByIdAsync(dto.AccountId);
            if (account == null || account.AccountStatusId != 1)
            {
                _logger.LogWarning("Account {AccountId} not found or inactive", dto.AccountId);
                throw new ArgumentException("Account not found or inactive");
            }

            // 2️⃣ Validate Card
            var card = await _cardRepository.GetByIdAsync(dto.CardId);
            if (card == null || card.CardStatusId != 1)
            {
                _logger.LogWarning("Card {CardId} not found or inactive", dto.CardId);
                throw new ArgumentException("Card not found or inactive");
            }

            // 3️⃣ Validate Location
            var location = await _locationRepository.GetByIdAsync(dto.LocationId);
            if (location == null)
            {
                _logger.LogWarning("Location {LocationId} not found", dto.LocationId);
                throw new ArgumentException("Location not found");
            }

            // 4️⃣ Validate Operator
            var operatorUser = await _operatorRepository.GetByIdAsync(dto.OperatorId);
            if (operatorUser == null || !operatorUser.IsActive)
            {
                _logger.LogWarning("Operator {OperatorId} not found or inactive", dto.OperatorId);
                throw new ArgumentException("Operator not found or inactive");
            }

            // 5️⃣ Rule validation
            if (dto.TransactionTypeId == 1) // ACCUMULATION
            {
                if (!dto.AccumulationRuleId.HasValue)
                {
                    _logger.LogWarning(
                        "Transaction requires an accumulation rule but none was provided. LocationId={LocationId}",
                        dto.LocationId);
                    throw new InvalidOperationException("Accumulation rule is required for this transaction");
                }

                var rule = await _accumulationRuleRepository.GetByIdAsync(dto.AccumulationRuleId.Value);

                if (rule == null || !rule.IsActive)
                {
                    _logger.LogWarning(
                        "Accumulation rule {RuleId} is not active or does not exist for location {LocationId}",
                        dto.AccumulationRuleId.Value, dto.LocationId);
                    throw new InvalidOperationException("Accumulation rule not active");
                }
            }

            if (dto.TransactionTypeId == 2) // REDEMPTION
            {
                // 1️⃣ Check if DTO provides a rule
                if (!dto.RedemptionRuleId.HasValue)
                {
                    _logger.LogWarning(
                        "Transaction requires a redemption rule but none was provided. LocationId={LocationId}",
                        dto.LocationId);
                    throw new InvalidOperationException("Redemption rule is required for this transaction");
                }

                // 2️⃣ Fetch rule
                var rule = await _redemptionRuleRepository.GetByIdAsync(dto.RedemptionRuleId.Value);

                // 3️⃣ Check existence and active status
                if (rule == null || !rule.IsActive)
                {
                    _logger.LogWarning(
                        "Redemption rule {RuleId} is not active or does not exist for location {LocationId}",
                        dto.RedemptionRuleId.Value, dto.LocationId);
                    throw new InvalidOperationException("Redemption rule not active");
                }
            }

            var transaction = _mapper.Map<PointTransaction>(dto);

            // 6️⃣ Adjust balance according to transaction type
            switch (dto.TransactionTypeId)
            {
                case 1: // ACCUMULATION
                case 4: // ADJUSTMENT_IN
                case 7: // TRANSFER_IN
                    account.PointsBalance += dto.Points;
                    _logger.LogInformation(
                        "Added {Points} points to AccountId={AccountId}. New balance={Balance}",
                        dto.Points, dto.AccountId, account.PointsBalance);
                    break;

                case 2: // REDEMPTION
                case 3: // ADJUSTMENT_OUT
                case 6: // TRANSFER_OUT
                    if (account.PointsBalance < dto.Points)
                    {
                        _logger.LogWarning(
                            "Insufficient points for AccountId={AccountId}. Requested={Requested}, Available={Available}",
                            dto.AccountId, dto.Points, account.PointsBalance);

                        throw new InvalidOperationException("Insufficient points");
                    }

                    account.PointsBalance -= dto.Points;

                    _logger.LogInformation(
                        "Removed {Points} points from AccountId={AccountId}. New balance={Balance}",
                        dto.Points, dto.AccountId, account.PointsBalance);
                    break;

                default:
                    throw new ArgumentException("Invalid transaction type");
            }

            _accountRepository.Update(account);

            transaction.TransactionStatusId = 2;
            await _transactionRepository.AddAsync(transaction);
            await _transactionRepository.SaveChangesAsync();

            _logger.LogInformation("Transaction {TransactionId} created successfully", transaction.Id);

            return _mapper.Map<PointTransactionResponseDto>(transaction);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error creating transaction for AccountId={AccountId}, CardId={CardId}",
                dto.AccountId, dto.CardId);

            throw;
        }
    }

    public async Task<PointTransactionResponseDto?> GetByIdAsync(int transactionId)
    {
        _logger.LogInformation("Fetching transaction {TransactionId}", transactionId);

        try
        {
            var tx = await _transactionRepository.GetByIdAsync(transactionId);
            if (tx == null)
            {
                _logger.LogWarning("Transaction {TransactionId} not found", transactionId);
                return null;
            }

            return _mapper.Map<PointTransactionResponseDto>(tx);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving transaction {TransactionId}", transactionId);
            throw;
        }
    }

    public async Task<List<PointTransactionResponseDto>> GetByUserAsync(int userId)
    {
        _logger.LogInformation("Fetching transactions for UserId={UserId}", userId);

        try
        {
            var txs = await _transactionRepository.Query()
                .Include(t => t.Account)
                .Include(t => t.Card)
                .Include(t => t.TransactionType)
                .Include(t => t.Status)
                .Where(t => t.Account.UserId == userId)
                .ToListAsync();

            _logger.LogInformation("{Count} transactions retrieved for UserId={UserId}", txs.Count, userId);
            return _mapper.Map<List<PointTransactionResponseDto>>(txs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching transactions for UserId={UserId}", userId);
            throw;
        }
    }

    public async Task<List<PointTransactionResponseDto>> GetByCardAsync(int cardId)
    {
        _logger.LogInformation("Fetching transactions for CardId={CardId}", cardId);

        try
        {
            var txs = await _transactionRepository.Query()
                .Include(t => t.TransactionType)
                .Include(t => t.Status)
                .Where(t => t.CardId == cardId)
                .ToListAsync();

            _logger.LogInformation("{Count} transactions retrieved for CardId={CardId}", txs.Count, cardId);
            return _mapper.Map<List<PointTransactionResponseDto>>(txs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching transactions for CardId={CardId}", cardId);
            throw;
        }
    }

    public async Task<List<PointTransactionResponseDto>> GetByAccountAsync(int accountId)
    {
        _logger.LogInformation("Fetching transactions for AccountId={AccountId}", accountId);

        try
        {
            var txs = await _transactionRepository.Query()
                .Include(t => t.TransactionType)
                .Include(t => t.Status)
                .Where(t => t.AccountId == accountId)
                .ToListAsync();

            _logger.LogInformation("{Count} transactions retrieved for AccountId={AccountId}", txs.Count, accountId);
            return _mapper.Map<List<PointTransactionResponseDto>>(txs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching transactions for AccountId={AccountId}", accountId);
            throw;
        }
    }

    public async Task<List<PointTransactionResponseDto>> FilterTransactionsAsync(
        int? userId = null,
        int? accountId = null,
        int? cardId = null,
        int? organizationId = null,
        int? transactionTypeId = null,
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        _logger.LogInformation("Filtering transactions: UserId={UserId}, AccountId={AccountId}, CardId={CardId}, TypeId={TypeId}, Start={Start}, End={End}",
            userId, accountId, cardId, transactionTypeId, startDate, endDate);

        try
        {
            var query = _transactionRepository.Query()
                .Include(t => t.Account)
                .Include(t => t.Card)
                .Include(t => t.TransactionType)
                .Include(t => t.Status)
                .AsQueryable();

            if (userId.HasValue) query = query.Where(t => t.Account.UserId == userId.Value);
            if (accountId.HasValue) query = query.Where(t => t.AccountId == accountId.Value);
            if (cardId.HasValue) query = query.Where(t => t.CardId == cardId.Value);
            if (transactionTypeId.HasValue) query = query.Where(t => t.TransactionTypeId == transactionTypeId.Value);
            if (startDate.HasValue) query = query.Where(t => t.CreatedAt >= startDate.Value);
            if (endDate.HasValue) query = query.Where(t => t.CreatedAt <= endDate.Value);

            var txs = await query.ToListAsync();
            _logger.LogInformation("{Count} transactions retrieved after filtering", txs.Count);

            return _mapper.Map<List<PointTransactionResponseDto>>(txs);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error filtering transactions");
            throw;
        }
    }

    public async Task<PagedResult<PointTransactionResponseDto>> GetPagedTransactionsAsync(int page, int pageSize)
    {
        _logger.LogInformation("Fetching transactions page {Page} size {PageSize}", page, pageSize);

        try
        {
            var query = _transactionRepository.Query()
                .Include(t => t.Account)
                .Include(t => t.Card)
                .Include(t => t.TransactionType)
                .Include(t => t.Status);

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            _logger.LogInformation("Retrieved {Count} transactions for page {Page}", items.Count, page);

            return new PagedResult<PointTransactionResponseDto>
            {
                Items = _mapper.Map<List<PointTransactionResponseDto>>(items),
                TotalCount = totalCount,
                TotalPages = totalPages
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paged transactions");
            throw;
        }
    }

    // === Points Calculations ===
    public async Task<int> GetTotalPointsAccumulatedAsync(int userId)
    {
        _logger.LogInformation("Calculating total points accumulated for UserId={UserId}", userId);

        try
        {
            // Only include transactions that increase the account balance
            var totalPoints = await _transactionRepository.Query()
                .Where(t => t.Account.UserId == userId &&
                            t.Status.Code == "COMPLETED" &&
                            (t.TransactionTypeId == 1 || t.TransactionTypeId == 4 || t.TransactionTypeId == 7))
                .SumAsync(t => t.Points);

            return totalPoints;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating total points accumulated for UserId={UserId}", userId);
            throw;
        }
    }

    public async Task<int> GetTotalPointsUsedAsync(int userId)
    {
        _logger.LogInformation("Calculating total points used for UserId={UserId}", userId);

        try
        {
            // Include all transactions that decrease account balance
            var totalUsed = await _transactionRepository.Query()
                .Where(t => t.Account.UserId == userId &&
                             t.Status.Code == "COMPLETED" &&
                            (t.TransactionTypeId == 2 || t.TransactionTypeId == 3 || t.TransactionTypeId == 6))
                .SumAsync(t => t.Points);

            return totalUsed;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating total points used for UserId={UserId}", userId);
            throw;
        }
    }

    public async Task<int> GetPointsBalanceAsync(int userId)
    {
        _logger.LogInformation("Calculating current points balance from transactions for UserId={UserId}", userId);

        try
        {
            var pointsIn = await _transactionRepository.Query()
                .Where(t => t.Account.UserId == userId &&
                            t.Status.Code == "COMPLETED" &&
                            (t.TransactionTypeId == 1 || t.TransactionTypeId == 4 || t.TransactionTypeId == 7))
                .SumAsync(t => t.Points);

            var pointsOut = await _transactionRepository.Query()
                .Where(t => t.Account.UserId == userId &&
                            t.Status.Code == "COMPLETED" &&
                            (t.TransactionTypeId == 2 || t.TransactionTypeId == 3 || t.TransactionTypeId == 6))
                .SumAsync(t => t.Points);

            var balance = pointsIn - pointsOut;

            _logger.LogInformation("Calculated points balance for UserId={UserId}: {Balance}", userId, balance);

            return balance;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating points balance for UserId={UserId}", userId);
            throw;
        }
    }

    public async Task<EcoImpactDto> CalculateEcoImpactAsync(int userId)
    {
        _logger.LogInformation("Calculating eco impact for UserId={UserId}", userId);

        try
        {
            // Sum all "in" transactions: ACCUMULATION, ADJUSTMENT_IN, TRANSFER_IN
            var totalPointsAccumulated = await _transactionRepository.Query()
                .Where(t => t.Account.UserId == userId &&
                            t.Status.Code == "COMPLETED" &&
                            (t.TransactionType.Code == "ACCUMULATION" ||
                             t.TransactionType.Code == "ADJUSTMENT_IN" ||
                             t.TransactionType.Code == "TRANSFER_IN"))
                .SumAsync(t => t.Points);

            int treesPlanted = totalPointsAccumulated / 100;
            double plasticSaved = totalPointsAccumulated / 50.0;
            double co2Offset = totalPointsAccumulated / 200.0;
            double waterSaved = (totalPointsAccumulated / 150.0) * 10;

            string ecoRank = totalPointsAccumulated switch
            {
                < 500 => "Seedling 🌱",
                < 2000 => "Sprout 🌿",
                < 5000 => "Tree 🌳",
                _ => "Forest Guardian 🌲"
            };

            _logger.LogInformation(
                "Eco impact for UserId={UserId}: Points={Points}, Trees={Trees}, Plastic={Plastic}kg, CO2={CO2}kg, Water={Water}L, Rank={Rank}",
                userId, totalPointsAccumulated, treesPlanted, plasticSaved, co2Offset, waterSaved, ecoRank);

            return new EcoImpactDto
            {
                TotalPointsAccumulated = totalPointsAccumulated,
                TreesPlanted = treesPlanted,
                PlasticSavedKg = Math.Round(plasticSaved, 2),
                CO2OffsetKg = Math.Round(co2Offset, 2),
                WaterSavedLiters = Math.Round(waterSaved, 1),
                EcoRank = ecoRank
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calculating eco impact for UserId={UserId}", userId);
            throw;
        }
    }
}