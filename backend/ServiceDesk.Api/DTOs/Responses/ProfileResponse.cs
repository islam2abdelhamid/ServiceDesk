namespace ServiceDesk.Api.DTOs.Responses;

public class ProfileResponse
{
    public int Id { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public required string Email { get; set; }

    public required string Role { get; set; }

    public required string Department { get; set; }

    public List<string> Permissions { get; set; } = [];

    public DateTimeOffset CreatedAt { get; set; }
}