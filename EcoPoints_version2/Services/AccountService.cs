using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;
using EcoPoints_version2.Models;
using EcoPoints_version2.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EcoPoints_version2.Services
{
    public class AccountService : IAccountService
    {
        private readonly IRepository<Account> _accountRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<AccountService> _logger;

        public AccountService(
            IRepository<Account> accountRepository,
            IRepository<User> userRepository,
            IMapper mapper,
            ILogger<AccountService> logger)
        {
            _accountRepository = accountRepository;
            _userRepository = userRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<AccountResponseDto?> GetByIdAsync(int accountId)
        {
            _logger.LogInformation("Fetching account {AccountId}", accountId);

            try
            {
                var account = await _accountRepository.GetByIdAsync(accountId);

                if (account == null)
                {
                    _logger.LogWarning("Account {AccountId} not found", accountId);
                    return null;
                }

                return _mapper.Map<AccountResponseDto>(account);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving account {AccountId}", accountId);
                throw;
            }
        }

        public async Task<List<AccountResponseDto>> GetByUserIdAsync(int userId)
        {
            _logger.LogInformation("Fetching accounts for user {UserId}", userId);

            try
            {
                var accounts = await _accountRepository
                    .Query()
                    .Where(a => a.UserId == userId)
                    .ToListAsync();

                return _mapper.Map<List<AccountResponseDto>>(accounts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving accounts for user {UserId}", userId);
                throw;
            }
        }

        public async Task<int> GetPointsBalanceAsync(int accountId)
        {
            _logger.LogInformation("Fetching points balance for account {AccountId}", accountId);

            try
            {
                var account = await _accountRepository.GetByIdAsync(accountId);

                if (account == null)
                {
                    _logger.LogWarning("Account {AccountId} not found", accountId);
                    throw new ArgumentException("Account not found");
                }

                return account.PointsBalance;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving balance for account {AccountId}", accountId);
                throw;
            }
        }

        public async Task<int> GetTotalPointsBalanceByUserAsync(int userId)
        {
            _logger.LogInformation("Calculating total points balance for user {UserId}", userId);

            try
            {
                var totalPoints = await _accountRepository
                    .Query()
                    .Where(a => a.UserId == userId)
                    .SumAsync(a => a.PointsBalance);

                return totalPoints;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating total points for user {UserId}", userId);
                throw;
            }
        }

        public async Task<AccountResponseDto?> LinkAccountToUserAsync(int userId, int accountTypeId)
        {
            _logger.LogInformation(
                "Linking account of type {AccountTypeId} to user {UserId}",
                accountTypeId, userId);

            try
            {
                // Check if user exists
                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    _logger.LogWarning("User {UserId} not found", userId);
                    throw new ArgumentException("User does not exist");
                }

                // Find first unused account of the given type
                var account = await _accountRepository.Query()
                    .Include(a => a.AccountType)
                    .Include(a => a.Status)
                    .Where(a => a.UserId == -1
                                && a.AccountTypeId == accountTypeId
                                && a.Id != -1) // exclude system account
                    .OrderBy(a => a.CreatedAt)
                    .FirstOrDefaultAsync();

                if (account == null)
                {
                    _logger.LogWarning(
                        "No unused account of type {AccountTypeId} available for linking to user {UserId}",
                        accountTypeId, userId);

                    throw new InvalidOperationException("No available accounts of this type to link");
                }

                // Link account to user
                account.UserId = userId;
                account.ModifiedAt = DateTime.UtcNow;

                _accountRepository.Update(account);
                await _accountRepository.SaveChangesAsync();

                _logger.LogInformation(
                    "Account {AccountId} successfully linked to user {UserId}",
                    account.Id, userId);

                return _mapper.Map<AccountResponseDto>(account);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error linking first unused account of type {AccountTypeId} to user {UserId}",
                    accountTypeId, userId);
                throw;
            }
        }

        public async Task<AccountResponseDto?> UpdateAccountStatusAsync(int accountId, int statusId)
        {
            _logger.LogInformation("Updating account {AccountId} status to {StatusId}", accountId, statusId);

            try
            {
                var account = await _accountRepository.GetByIdAsync(accountId);

                if (account == null)
                {
                    _logger.LogWarning("Account {AccountId} not found", accountId);
                    return null;
                }

                account.AccountStatusId = statusId;
                account.ModifiedAt = DateTime.UtcNow;

                _accountRepository.Update(account);
                await _accountRepository.SaveChangesAsync();

                _logger.LogInformation("Account {AccountId} status updated", accountId);

                return _mapper.Map<AccountResponseDto>(account);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating account status {AccountId}", accountId);
                throw;
            }
        }

        public async Task<PagedResult<AccountResponseDto>> GetPagedAccountsAsync(int page, int pageSize)
        {
            _logger.LogInformation("Fetching accounts page {Page} size {PageSize}", page, pageSize);

            try
            {
                var query = _accountRepository.Query();

                var totalCount = await query.CountAsync();
                var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                var accounts = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return new PagedResult<AccountResponseDto>
                {
                    Items = _mapper.Map<List<AccountResponseDto>>(accounts),
                    TotalCount = totalCount,
                    TotalPages = totalPages
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving paged accounts");
                throw;
            }
        }
    }
}