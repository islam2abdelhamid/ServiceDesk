using ServiceDesk.Api.DTOs.Requests;
using ServiceDesk.Api.DTOs.Responses;

namespace ServiceDesk.Api.Interfaces;
public interface IUserService
{
    public Task<LoginResponse> ValidateUserLogin(LoginRequestDto loginRequest);
    public Task<RegisterResponse> CreateUser(RegisterUserRequestDto registerUserRequest);
}