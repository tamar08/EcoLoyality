using EcoPoints_version2.Dtos;
using EcoPoints_version2.Entities;
using EcoPoints_version2.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EcoPoints_version2.Services
{
    public class AuthorizationService : IAuthorizationService
    {
        private readonly IRepository<User> _userRepo;
        private readonly IRepository<Operator> _operatorRepo;
        private readonly JwtService _jwt;

        public AuthorizationService(
            IRepository<User> userRepo,
            IRepository<Operator> operatorRepo,
            JwtService jwt)
        {
            _userRepo = userRepo;
            _operatorRepo = operatorRepo;
            _jwt = jwt;
        }

        public async Task<bool> RegisterUserAsync(UserRegisterDto dto)
        {
            var existing = await _userRepo.Query()
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (existing != null)
                return false;

            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PersonalNumber = dto.PersonalNumber,
                BirthDate = dto.BirthDate,
                Sex = dto.Sex,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                UserStatusId = 1,
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow
            };

            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RegisterOperatorAsync(OperatorRegisterDto dto)
        {
            var existing = await _operatorRepo.Query()
                .FirstOrDefaultAsync(o => o.Email == dto.Email);

            if (existing != null)
                return false;

            var op = new Operator
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                LocationId = dto.LocationId,
                OperatorRoleId = dto.OperatorRoleId,
                CreatedAt = DateTime.UtcNow
            };

            await _operatorRepo.AddAsync(op);
            await _operatorRepo.SaveChangesAsync();

            return true;
        }

        public async Task<LoginResponseDto?> LoginUserAsync(UserLoginDto dto)
        {
            var user = await _userRepo.Query()
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
                return null;

            bool ok = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!ok)
                return null;

            var token = _jwt.GenerateToken(user.Id, user.Email, "User");

            return new LoginResponseDto
            {
                Token = token,
                Role = "User"
            };
        }

        public async Task<LoginResponseDto?> LoginOperatorAsync(OperatorLoginDto dto)
        {
            var op = await _operatorRepo.Query()
                .Include(o => o.Role)
                .FirstOrDefaultAsync(o => o.Email == dto.Email);

            if (op == null)
                return null;

            bool ok = BCrypt.Net.BCrypt.Verify(dto.Password, op.PasswordHash);
            if (!ok)
                return null;

            var token = _jwt.GenerateToken(op.Id, op.Email, op.Role.Code);

            return new LoginResponseDto
            {
                Token = token,
                Role = op.Role.Code
            };
        }
    }
}