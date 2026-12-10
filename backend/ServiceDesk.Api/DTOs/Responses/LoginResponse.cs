namespace ServiceDesk.Api.DTOs.Responses;
public class LoginResponse
{
    public required string AccessToken { get; set; }
    public required DateTimeOffset ExpiresAt { get; set; }
    public string TokenType { get; set; } = "Bearer";
}