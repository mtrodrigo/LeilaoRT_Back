using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Services.Results;

namespace LeilaoRT.Api.Services.Interfaces
{
    public interface IAuthService
    {
        public Task<RegisterResult> Register(RegisterRequest request);
        public Task<LoginResult> Login(LoginRequest request);
    }
}
