using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Mappers;
using LeilaoRT.Api.Services.Interfaces;
using LeilaoRT.Api.Services.Results;
using LeilaoRT.Domain.Entities;
using LeilaoRT.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeilaoRT.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ITokenService _tokenService;
        public AuthController(IAuthService authService, ITokenService tokenService)
        {
            _authService = authService;
            _tokenService = tokenService;             
        }

        [HttpPost("register")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register(RegisterRequest request)
        { 
            RegisterResult result = await _authService.Register(request);
            if(!result.Success)
            {
                switch (result.Error)
                {
                    case RegisterError.EmailAlreadyExists:
                        return Conflict(new ErrorResponse
                        {
                            StatusCode = StatusCodes.Status409Conflict,
                            Message = "Email already exists"
                        });
                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError,
                                          new ErrorResponse
                                          {
                                              StatusCode = StatusCodes.Status500InternalServerError,
                                              Message = "Unexpected error while creating the user"
                                          });
                }
            }
            if (result.User == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                                  new ErrorResponse
                                  {
                                      StatusCode = StatusCodes.Status500InternalServerError,
                                      Message = "Unexpected error while creating the user."
                                  });
            }
            User user = result.User;
            UserResponse response = UserMapper.ToResponse(user);

            return StatusCode(StatusCodes.Status201Created, response);

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        { 
            LoginResult result = await _authService.Login(request);
            if(!result.Success)
            {
                switch (result.Error)
                {
                    case LoginError.InvalidCredentials:
                        return Unauthorized(new ErrorResponse
                        {
                            StatusCode = StatusCodes.Status401Unauthorized,
                            Message = "Invalid email or password."
                        });
                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError,
                                          new ErrorResponse
                                          {
                                              StatusCode = StatusCodes.Status500InternalServerError,
                                              Message = "Unexpected error while login"
                                          });

                }
            }
            if (result.User == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                                  new ErrorResponse
                                  {
                                      StatusCode = StatusCodes.Status500InternalServerError,
                                      Message = "Unexpected error while login."
                                  });
            }
            User user = result.User;
            string token = _tokenService.GenerateToken(user);
            UserResponse userResponse = UserMapper.ToResponse(user);

            LoginResponse response = new LoginResponse
            {
                Token = token,
                User = userResponse
            };

            return Ok(response);
        }
    }
}
