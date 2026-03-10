using AutoMapper;
using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;
using EcoPoints_version2.Models;
using EcoPoints_version2.Repositories;
using EcoPoints_version2.Services;
using Microsoft.EntityFrameworkCore;

public class UserService : IUserService
{
    private readonly IRepository<User> _userRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IRepository<User> userRepository,
        IMapper mapper,
        ILogger<UserService> logger)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<UserResponseDto?> GetByIdAsync(int userId)
    {
        _logger.LogInformation("Fetching user {UserId}", userId);

        try
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                _logger.LogWarning("User {UserId} not found", userId);
                return null;
            }

            return _mapper.Map<UserResponseDto>(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user {UserId}", userId);
            throw;
        }
    }

    public async Task<UserResponseDto?> GetByPersonalNumberAsync(string personalNumber)
    {
        _logger.LogInformation("Fetching user with personal number {PersonalNumber}", personalNumber);

        try
        {
            var user = await _userRepository
                .Query()
                .FirstOrDefaultAsync(x => x.PersonalNumber == personalNumber);

            if (user == null)
            {
                _logger.LogWarning("User with personal number {PersonalNumber} not found", personalNumber);
                return null;
            }

            return _mapper.Map<UserResponseDto>(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user with personal number {PersonalNumber}", personalNumber);
            throw;
        }
    }

    public async Task<UserResponseDto?> UpdateProfileAsync(int userId, UpdateUserProfileDto dto)
    {
        _logger.LogInformation("Updating user profile {UserId}", userId);

        try
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                _logger.LogWarning("User {UserId} not found", userId);
                return null;
            }

            _mapper.Map(dto, user);

            user.ModifiedAt = DateTime.UtcNow;

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            _logger.LogInformation("User {UserId} updated successfully", userId);

            return _mapper.Map<UserResponseDto>(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {UserId}", userId);
            throw;
        }
    }

    public async Task<bool> ChangeUserStatusAsync(int userId, int newStatusId)
    {
        _logger.LogInformation("Changing status for user {UserId} to {StatusId}", userId, newStatusId);

        try
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                _logger.LogWarning("User {UserId} not found", userId);
                return false;
            }

            if (user.UserStatusId == 4) // CLOSED
            {
                _logger.LogWarning("Cannot change status of closed user {UserId}", userId);
                throw new InvalidOperationException("Cannot change status of a closed user");
            }

            // Defining allowed transitions based on current status
            var allowedTransitions = new Dictionary<int, List<int>>
        {
            { 1, new List<int> { 2, 3, 4 } }, // ACTIVE → BLOCKED, SUSPENDED, CLOSED
            { 2, new List<int> { 1, 4 } },    // BLOCKED → ACTIVE, CLOSED
            { 3, new List<int> { 1, 4 } },    // SUSPENDED → ACTIVE, CLOSED
        };

            if (!allowedTransitions.TryGetValue(user.UserStatusId, out var allowed) || !allowed.Contains(newStatusId))
            {
                _logger.LogWarning("Invalid status transition from {CurrentStatus} to {NewStatus} for user {UserId}", user.UserStatusId, newStatusId, userId);
                throw new InvalidOperationException("Invalid status transition");
            }

            user.UserStatusId = newStatusId;
            user.ModifiedAt = DateTime.UtcNow;

            _userRepository.Update(user);
            await _userRepository.SaveChangesAsync();

            _logger.LogInformation("User {UserId} status changed from {OldStatus} to {NewStatus}", userId, user.UserStatusId, newStatusId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error changing status for user {UserId}", userId);
            throw;
        }
    }

    public Task<bool> ActivateUserAsync(int userId) => ChangeUserStatusAsync(userId, 1); // ACTIVE
    public Task<bool> BlockUserAsync(int userId) => ChangeUserStatusAsync(userId, 2);    // BLOCKED
    public Task<bool> SuspendUserAsync(int userId) => ChangeUserStatusAsync(userId, 3);  // SUSPENDED
    public Task<bool> CloseUserAsync(int userId) => ChangeUserStatusAsync(userId, 4);    // CLOSED

    public async Task<List<UserResponseDto>> GetAllUsersAsync()
    {
        _logger.LogInformation("Fetching all users");

        try
        {
            var users = await _userRepository.ListAllAsync();

            _logger.LogInformation("{Count} users retrieved", users.Count);

            return _mapper.Map<List<UserResponseDto>>(users);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving users");
            throw;
        }
    }

    public async Task<PagedResult<UserResponseDto>> GetPagedUsersAsync(int page, int pageSize)
    {
        _logger.LogInformation("Fetching users page {Page} size {PageSize}", page, pageSize);

        try
        {
            var query = _userRepository.Query();

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var users = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<UserResponseDto>
            {
                Items = _mapper.Map<List<UserResponseDto>>(users),
                TotalCount = totalCount,
                TotalPages = totalPages
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving paged users");
            throw;
        }
    }
}