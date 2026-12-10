using ServiceDesk.Api.DTOs.Responses;
using ServiceDesk.Api.Entities;

namespace ServiceDesk.Api.Interfaces;
public interface ITokenService
{
    public LoginResponse GenerateToken(User user);
}