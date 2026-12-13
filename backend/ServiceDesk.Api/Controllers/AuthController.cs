using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceDesk.Api.Common;
using ServiceDesk.Api.DTOs.Requests;
using ServiceDesk.Api.DTOs.Responses;
using ServiceDesk.Api.Interfaces;

namespace ServiceDesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IUserService userService) : ControllerBase
{

    [HttpPost("login")]
    [ProducesResponseType<LoginResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginRequestDto loginRequest)
    {
        var result = await userService.ValidateUserLogin(loginRequest);

        if (!result.IsSuccess) return Unauthorized(new { result.ErrorCode });

        return Ok(result.Data);
    }

    [HttpPost("register")]
    [ProducesResponseType<RegisterResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterUserRequestDto registerUserRequestDto)
    {
        var result = await userService.CreateUser(registerUserRequestDto);

        if (result.IsSuccess) return StatusCode(StatusCodes.Status201Created, result.Data);

        return result.ErrorCode switch
        {
            ErrorCodes.EmailAlreadyExists => Conflict(new { result.ErrorCode }),
            ErrorCodes.DepartmentInactive => BadRequest(new { result.ErrorCode }),
            ErrorCodes.DepartmentNotFound => BadRequest(new { result.ErrorCode }),
            _ => Problem(statusCode: 500)
        };
    }

    [Authorize]
    [HttpGet("profile")]
    [ProducesResponseType<ProfileResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProfile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out int id)) return Unauthorized();

        var result = await userService.GetUserProfileById(id);

        if (result.IsSuccess) return Ok(result.Data);


        return result.ErrorCode switch
        {
            ErrorCodes.UserNotFound => NotFound(result.ErrorCode),
            _ => Problem(statusCode: 500)
        };
    }
}