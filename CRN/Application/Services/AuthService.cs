using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;

        public AuthService(
            IUserRepository userRepository,
            IJwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            try
            {
                var existingUser = await _userRepository.GetByEmailAsync(dto.Email);

                if (existingUser != null)
                    throw new Exception("Email already exists.");

                var user = new User
                {
                    UserName = dto.UserName,
                    Email = dto.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                    CreatedOn = DateTime.UtcNow
                };

                await _userRepository.AddAsync(user);
                await _userRepository.SaveChangesAsync();

                return "User registered successfully.";
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while registering the user.", ex);
            }
        }

        public async Task<TokenDto> LoginAsync(LoginDto dto)
        {
            try
            {
                var user = await _userRepository.GetByEmailAsync(dto.Email);

                if (user == null)
                    throw new Exception("Invalid email.");

                bool validPassword = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

                if (!validPassword)
                    throw new Exception("Invalid password.");

                var accessToken = _jwtService.GenerateAccessToken(user);

                var refreshToken = _jwtService.GenerateRefreshToken();

                user.RefreshTokens.Add(new RefreshToken
                {
                    Token = refreshToken,
                    ExpiryDate = DateTime.UtcNow.AddDays(7),
                    CreatedOn = DateTime.UtcNow,
                    IsRevoked = false
                });

                await _userRepository.SaveChangesAsync();

                return new TokenDto
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken
                };
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while logging in.", ex);
            }
        }

        public async Task<TokenDto> RefreshTokenAsync(string refreshToken)
        {
            try
            {
                var storedToken = await _userRepository.GetRefreshTokenAsync(refreshToken);

                if (storedToken == null)
                    throw new Exception("Invalid refresh token.");

                if (storedToken.IsRevoked)
                    throw new Exception("Refresh token has been revoked.");

                if (storedToken.ExpiryDate < DateTime.UtcNow)
                    throw new Exception("Refresh token has expired.");

                var user = storedToken.User;

                if (user == null)
                    throw new Exception("User not found.");

                var accessToken = _jwtService.GenerateAccessToken(user);

                var newRefreshToken = _jwtService.GenerateRefreshToken();

                // Revoke old refresh token
                storedToken.IsRevoked = true;

                // Save new refresh token
                user.RefreshTokens.Add(new RefreshToken
                {
                    Token = newRefreshToken,
                    CreatedOn = DateTime.UtcNow,
                    ExpiryDate = DateTime.UtcNow.AddDays(7),
                    IsRevoked = false
                });

                await _userRepository.SaveChangesAsync();

                return new TokenDto
                {
                    AccessToken = accessToken,
                    RefreshToken = newRefreshToken
                };
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while refreshing the token.", ex);
            }
        }
    }
}
