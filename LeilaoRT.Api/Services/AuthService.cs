using LeilaoRT.Api.Data;
using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Helpers;
using LeilaoRT.Api.Services.Interfaces;
using LeilaoRT.Api.Services.Results;
using LeilaoRT.Domain.Entities;
using LeilaoRT.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LeilaoRT.Api.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;

        public AuthService (AppDbContext context, PasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<RegisterResult> Register(RegisterRequest request)
        {
            string normalizedEmail = EmailHelper.Normalize(request.Email);
            bool emailExists = await _context.Users
                .AnyAsync(e => e.Email == normalizedEmail);
            if (emailExists)
            {
                return RegisterResult.CreateFailure(RegisterError.EmailAlreadyExists);
            }

            User user = new User(request.Name,
                                 normalizedEmail);

            string passwordHash = _passwordHasher.HashPassword(user,request.Password);
            user.SetPasswordHash(passwordHash);

            try
            {
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            catch(DbUpdateException ex)
            {
                if (SqlExceptionHelper.IsUniqueConstraintViolation(ex, "IX_User_Email"))
                {
                    return RegisterResult.CreateFailure(RegisterError.EmailAlreadyExists);
                }
                throw;
            }

            return RegisterResult.CreateSuccess(user);
        }

        public async Task<LoginResult> Login(LoginRequest request)
        {
            string normalizedEmail = EmailHelper.Normalize(request.Email);
            User? user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == normalizedEmail);
                
            if (user == null) return LoginResult.CreateFailure(LoginError.InvalidCredentials);
            
            PasswordVerificationResult verifyPassword = 
                _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (verifyPassword == PasswordVerificationResult.Failed) 
                return LoginResult.CreateFailure(LoginError.InvalidCredentials);
            
            return LoginResult.CreateSuccess(user);
        }
    }
}
