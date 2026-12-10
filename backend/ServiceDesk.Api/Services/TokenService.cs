using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ServiceDesk.Api.Configurations;
using ServiceDesk.Api.DTOs.Responses;
using ServiceDesk.Api.Entities;
using ServiceDesk.Api.Interfaces;

namespace ServiceDesk.Api.Services;
public class TokenService(IOptions<JwtSettings> Jwtoptions, ILogger logger) : ITokenService
{
    public LoginResponse GenerateToken(User user)
    {
        var settings = Jwtoptions.Value;
        var now = DateTimeOffset.UtcNow;

        var expiresAt = now.AddMinutes(settings.ExpirationInMinutes);

        var claims = new List<Claim> {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

            new("first_name", user.FirstName),
            new("last_name", user.LastName),
            new("role", user.Role.Name),
            new("department_id", user.DepartmentId.ToString())
        };

        foreach (var permission in user.Role.Permissions)
        {
            claims.Add(new Claim(
                "permission",
                permission.Code
            ));
        }

        var key = new SymmetricSecurityKey(
          Convert.FromBase64String(settings.Key)
      );

        var credentials = new SigningCredentials(
             key,
             SecurityAlgorithms.HmacSha256
         );

        var token = new JwtSecurityToken(
         issuer: settings.Issuer,
         audience: settings.Audience,
         claims: claims,
         notBefore: now.UtcDateTime,
         expires: expiresAt.UtcDateTime,
         signingCredentials: credentials
     );

        logger.LogInformation("Token generated for user {UserId}", user.Id);
        return new LoginResponse
        {
            AccessToken = new JwtSecurityTokenHandler()
                    .WriteToken(token),

            ExpiresAt = expiresAt
        };
    }
}