using System.ComponentModel.DataAnnotations;

namespace ServiceDesk.Api.DTOs.Requests;
public class RegisterUserRequestDto
{
    [Required]
    [MaxLength(100)]
    public required string FirstName { get; set; }

    [Required]
    [MaxLength(100)]
    public required string LastName { get; set; }

    [Required]
    [EmailAddress]
    [MaxLength(256)]
    public required string Email { get; set; }

    [Required]
    [MinLength(8)]
    [MaxLength(128)]
    public required string Password { get; set; }

    [Required]
    [Compare(nameof(Password))]
    public required string PasswordConfirmation { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int DepartmentId { get; set; }

}