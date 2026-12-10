namespace ServiceDesk.Api.DTOs.Responses;
public class RegisterResponse
{
    public int Id { get; set; }

    public required string FirstName { get; set; }

    public required string LastName { get; set; }

    public required string Email { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}