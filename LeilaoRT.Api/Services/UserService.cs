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
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;
        private readonly ICurrentUserService _currentUserService;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly ITemporaryPasswordGenerator _temporaryPasswordGenerator;
        public UserService(AppDbContext context, 
                           ICurrentUserService currentUserService, 
                           PasswordHasher<User> passwordHasher, 
                           ITemporaryPasswordGenerator temporaryPasswordGenerator)
        {
            _context = context;
            _currentUserService = currentUserService;
            _passwordHasher = passwordHasher;
            _temporaryPasswordGenerator = temporaryPasswordGenerator;
        }

        
        public async Task<UpdateUserRoleResult> UpdateRole(int id, UpdateUserRoleRequest request)
        {
            User? user = await _context.Users
                .FirstOrDefaultAsync(u =>  u.Id == id);
            if (user == null)
                return UpdateUserRoleResult.CreateFailure(UpdateUserRoleError.UserNotFound);
            if (request.Role == null)
                return UpdateUserRoleResult.CreateFailure(UpdateUserRoleError.InvalidRole);
            bool roleIsValid = Enum.IsDefined(typeof(UserRole), request.Role.Value);
            if (!roleIsValid)
                return UpdateUserRoleResult.CreateFailure(UpdateUserRoleError.InvalidRole);
            int? currentUserId = _currentUserService.UserId;
            if (currentUserId == null)
                throw new InvalidOperationException(
                    "Authenticated user id was not found.");
            if (currentUserId == id && request.Role.Value == UserRole.User)
                return UpdateUserRoleResult.CreateFailure(UpdateUserRoleError.CannotChangeOwnAdminRole);

            user.ChangeRole(request.Role.Value);

            await _context.SaveChangesAsync();

            return UpdateUserRoleResult.CreateSuccess(user);

        }

        public async Task<List<User>> GetAll()
        {
            return await _context.Users
                .ToListAsync();
        }

        public async Task<User?> GetById(int id)
        {
            return await _context.Users
                .FirstOrDefaultAsync (u => u.Id == id);
        }

        public async Task<DeleteUserResult> Delete(int id)
        {
            User? user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
                return DeleteUserResult.CreateFailure(DeleteUserError.UserNotFound);
            int? currentUserId = _currentUserService.UserId;
            if (currentUserId == null)
                throw new InvalidOperationException(
                    "Authenticated user id was not found.");
            if (currentUserId == id)
                return DeleteUserResult.CreateFailure(DeleteUserError.CannotDeleteOwnUser);

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return DeleteUserResult.CreateSuccess();
        }

        public async Task<ResetPasswordResult> ResetPassword(int id, ResetPasswordRequest request)
        {
            User? user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
                return ResetPasswordResult.CreateFailure(ResetPasswordError.UserNotFound);

            string normalizedEmail = EmailHelper.Normalize(request.Email);
            if (user.Email != normalizedEmail)
                return ResetPasswordResult.CreateFailure(ResetPasswordError.UserDataMismatch);

            int? currentUserId = _currentUserService.UserId;
            if (currentUserId == null)
                throw new InvalidOperationException(
                    "Authenticated user id was not found.");
            if (currentUserId == id)
                return ResetPasswordResult.CreateFailure(ResetPasswordError.CannotResetOwnPassword);

            string temporaryPassaword = _temporaryPasswordGenerator.Generate();

            string passwordHash = _passwordHasher.HashPassword(user,  temporaryPassaword);
            
            user.SetPasswordHash(passwordHash);
            user.RequirePasswordChange();

            await _context.SaveChangesAsync();

            return ResetPasswordResult.CreateSuccess(temporaryPassaword);
        }

        public async Task<ChangePasswordResult> ChangePassword(ChangePasswordRequest request)
        {
            int? currentUserId = _currentUserService.UserId;
            if (currentUserId == null)
                throw new InvalidOperationException(
                    "Authenticated user id was not found.");

            User? user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == currentUserId);
            if(user == null)
            {
                return ChangePasswordResult.CreateFailure(ChangePasswordError.UserNotFound);
            }

            PasswordVerificationResult currentPasswordVerify =
                _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword);
            if (currentPasswordVerify == PasswordVerificationResult.Failed)
            {
                return ChangePasswordResult.CreateFailure(ChangePasswordError.InvalidCurrentPassword);
            }

            PasswordVerificationResult newPasswordVerify =
                _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.NewPassword);
            if (newPasswordVerify != PasswordVerificationResult.Failed)
            {
                return ChangePasswordResult.CreateFailure(ChangePasswordError.SamePassword);
            }

            string newPasswordHash = _passwordHasher.HashPassword(user, request.NewPassword);

            user.SetPasswordHash(newPasswordHash);
            user.CompletePasswordChange();

            await _context.SaveChangesAsync();

            return ChangePasswordResult.CreateSuccess();
        }
    }
}
