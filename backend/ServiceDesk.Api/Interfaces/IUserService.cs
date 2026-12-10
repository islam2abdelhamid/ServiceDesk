using ServiceDesk.Api.Common;
using ServiceDesk.Api.DTOs.Requests;
using ServiceDesk.Api.DTOs.Responses;

namespace ServiceDesk.Api.Interfaces;
public interface IUserService
{
    public Task<Result<LoginResponse>> ValidateUserLogin(LoginRequestDto loginRequest);
    public Task<Result<RegisterResponse>> CreateUser(RegisterUserRequestDto registerUserRequest);

    public Task<Result<ProfileResponse>> GetUserProfileById(int id);
}