using Microsoft.AspNetCore.Identity;
using RealTimeChatApp.Application.DTOs;
using RealTimeChatApp.Application.Interfaces;
using RealTimeChatApp.Domain.Entities;

namespace RealTimeChatApp.Application.Services
{
    public class AuthService:IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly ITokenService _tokenService;

        public AuthService(IUserRepository userRepo, IPasswordHasher<User> passwordHasher, ITokenService tokenService)
        {
            _userRepo = userRepo;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
        }

        public async Task<AuthResultDto> LoginAsync(LoginDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(dto.Email);
            if (user == null)
            {
                return new AuthResultDto { Success = false, Error = "Invalid credential" };
            }
            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                return new AuthResultDto { Success = false, Error = "Invalid credentials" };
            }
            var token = _tokenService.CreateToken(user);
            return new AuthResultDto { Success = true, Token = token };

        }

        public async Task<AuthResultDto> RegisterAsync(RegisterDto dto)
        {
            var existing = await _userRepo.GetByEmailAsync(dto.Email);
            if (existing != null)
            {
                return new AuthResultDto { Success = false, Error = "Email already registered" };

            }
            var user = new User
            {
                Email = dto.Email,
                UserName = dto.UserName
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);
            await _userRepo.AddAsync(user);
            var token = _tokenService.CreateToken(user);
            return new AuthResultDto { Success = true, Token = token };

        }
    }
}
