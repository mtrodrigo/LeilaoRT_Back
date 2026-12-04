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
    [Authorize(Roles = "Admin")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPatch("{id}/role")]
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
    }
}
