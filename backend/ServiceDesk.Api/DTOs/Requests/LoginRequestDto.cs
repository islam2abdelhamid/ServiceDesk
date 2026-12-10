using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.Api.DTOs.Requests;

public class LoginRequestDto
{
    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    public required string Password { get; set; }
}