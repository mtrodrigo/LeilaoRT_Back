using LeilaoRT.Api.DTOs;
using LeilaoRT.Api.Mappers;
using LeilaoRT.Api.Services.Interfaces;
using LeilaoRT.Api.Services.Results;
using LeilaoRT.Domain.Entities;
using LeilaoRT.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;

namespace LeilaoRT.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPatch("{id}/role")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateRole(int id, UpdateUserRoleRequest request)
        {
            UpdateUserRoleResult result = await _userService.UpdateRole(id, request);

            if (!result.Success)
            {
                switch (result.Error)
                {
                    case UpdateUserRoleError.UserNotFound:
                        return NotFound(new ErrorResponse
                        {
                            StatusCode = StatusCodes.Status404NotFound,
                            Message = "User not found"
                        });
                    case UpdateUserRoleError.InvalidRole:
                        return BadRequest(new ErrorResponse
                        {
                            StatusCode = StatusCodes.Status400BadRequest,
                            Message = "User role not found"
                        });
                    case UpdateUserRoleError.CannotChangeOwnAdminRole:
                        return Conflict(new ErrorResponse
                        {
                            StatusCode = StatusCodes.Status409Conflict,
                            Message = "An administrator cannot remove their own admin role."
                        });
                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError,
                                          new ErrorResponse
                                          {
                                              StatusCode = StatusCodes.Status500InternalServerError,
                                              Message = "Unexpected error while updating the user role."
                                          });
                }
            }
            if (result.User == null)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                                      new ErrorResponse
                                      {
                                          StatusCode = StatusCodes.Status500InternalServerError,
                                          Message = "Unexpected error while updating the user role."
                                      });
            }

            User user = result.User;
            return Ok(UserMapper.ToResponse(user));
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            List<User> users = await _userService.GetAll();
            List<UserResponse> response = users
                .Select(u => UserMapper.ToResponse(u))
                .ToList();

            return Ok(response);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetById(int id)
        {
            User? user = await _userService.GetById(id);

            if (user == null)
            {
                return NotFound(new ErrorResponse
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = "User not found"
                });
            }

            return Ok(UserMapper.ToResponse(user));

        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            DeleteUserResult result = await _userService.Delete(id);

            if (!result.Success)
            {
                switch(result.Error)
                {
                    case DeleteUserError.UserNotFound:
                        return NotFound(new ErrorResponse
                        {
                            StatusCode= StatusCodes.Status404NotFound,
                            Message = "User not found"
                        });
                    case DeleteUserError.CannotDeleteOwnUser:
                        return Conflict(new ErrorResponse
                        {
                            StatusCode = StatusCodes.Status409Conflict,
                            Message = "An administrator cannot delete their own user."
                        });
                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new ErrorResponse
                            {
                                Message = "Unexpected error while deleting the user.",
                                StatusCode = StatusCodes.Status500InternalServerError
                            });
                }
            }
            return NoContent();
        }

        [HttpPost("{id}/reset-password")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResetPassword(int id, ResetPasswordRequest request)
        {
            ResetPasswordResult result = await _userService.ResetPassword(id, request);

            if(!result.Success)
            {
                switch(result.Error)
                {
                    case ResetPasswordError.UserNotFound:
                        return NotFound(new ErrorResponse
                        {
                            StatusCode = StatusCodes.Status404NotFound,
                            Message = "User not found"
                        });
                    case ResetPasswordError.UserDataMismatch:
                        return BadRequest(new ErrorResponse
                        {
                            StatusCode = StatusCodes.Status400BadRequest,
                            Message = "User data mismatch"
                        });
                    case ResetPasswordError.CannotResetOwnPassword:
                        return Conflict(new ErrorResponse
                        {
                            StatusCode = StatusCodes.Status409Conflict,
                            Message = "You cannot reset your own password."
                        });
                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new ErrorResponse
                            {
                                StatusCode = StatusCodes.Status500InternalServerError,
                                Message = "Unexpected error while resetting the password."
                            });
                }
            }

            if (result.TemporaryPassword == null)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new ErrorResponse
                    {
                        StatusCode = StatusCodes.Status500InternalServerError,
                        Message = "Unexpected error while resetting the password."
                    });
            }

            ResetPasswordResponse response = new ResetPasswordResponse
            {
                TemporaryPassword = result.TemporaryPassword,
                MustChangePassword = true
            };

            return Ok(response);
        }

        [HttpPatch("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
        {
            ChangePasswordResult result = await _userService.ChangePassword(request);

            if (!result.Success)
            {
                switch(result.Error)
                {
                    case ChangePasswordError.UserNotFound:
                        return NotFound(new ErrorResponse
                        {
                            StatusCode = StatusCodes.Status404NotFound,
                            Message = "User not found"
                        });
                    case ChangePasswordError.InvalidCurrentPassword:
                        return BadRequest(new ErrorResponse
                        {
                            StatusCode = StatusCodes.Status400BadRequest,
                            Message = "Invalid current password"
                        });
                    case ChangePasswordError.SamePassword:
                        return Conflict(new ErrorResponse
                        {
                            StatusCode = StatusCodes.Status409Conflict,
                            Message = "New password must be different from the current password."
                        });
                    default:
                        return StatusCode(StatusCodes.Status500InternalServerError,
                            new ErrorResponse
                            {
                                StatusCode = StatusCodes.Status500InternalServerError,
                                Message = "Unexpected error while changing the password."
                            });
                }


            }

            return NoContent();
        }
    }
}
