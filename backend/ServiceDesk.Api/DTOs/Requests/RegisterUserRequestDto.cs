using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.Api.DTOs.Requests;
public class RegisterUserRequestDto
{
    [Required]
    [MaxLength(255)]
    public required string FirstName { get; set; }

    [Required]
    [MaxLength(255)]
    public required string LastName { get; set; }

    [Required]
    [EmailAddress]
    public required string Email { get; set; }

    [Required]
    [MinLength(8)]
    [MaxLength(128)]
    public required string Password { get; set; }

    [Required]
    [Compare(nameof(Password))]
    public required string PasswordConfirmation { get; set; }

    [Required]
    public int DepartmentId { get; set; }

}