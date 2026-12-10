using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using ServiceDesk.Api.DTOs.Requests;
using ServiceDesk.Api.Interfaces;

namespace ServiceDesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IUserService userService) : ControllerBase
{

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDto loginRequest)
    {
        var result = await userService.ValidateUserLogin(loginRequest);

        if (!result.IsSuccess) return Unauthorized(new { result.ErrorCode });

        return Ok(result.Data);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserRequestDto registerUserRequestDto)
    {

        var result = await userService.CreateUser(registerUserRequestDto);

        if (!result.IsSuccess) return BadRequest(new { result.ErrorCode });

        return StatusCode(StatusCodes.Status201Created, result.Data);
    }
}