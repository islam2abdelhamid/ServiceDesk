using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.Api.Configurations;
public class AdminSettings
{
    [Required]
    public required string Email { get; set; }

    [Required]
    public required string FirstName { get; set; }

    [Required]
    public required string LastName { get; set; }

    [Required]
    public required string Password { get; set; }
}