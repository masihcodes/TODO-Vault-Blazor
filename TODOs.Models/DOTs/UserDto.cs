using System.ComponentModel.DataAnnotations;
using TODOs.Models.Enums;

namespace TODOs.Models.DOTs;

public record RegisterDto
{
    [Required(ErrorMessage = "Name is required")]
    [MaxLength(50, ErrorMessage = "Name must be less than 50 characters")]
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
    public required string Name { get; set; }

    [EmailAddress(ErrorMessage = "Email is not valid")]
    [Required(ErrorMessage = "Email is required")]
    [MaxLength(100, ErrorMessage = "Email must be less than 100 characters")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "Password is required")]
    [MaxLength(100, ErrorMessage = "Password must be less than 100 characters")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    public required string Password { get; set; }
}

public record LoginDto
{
    [EmailAddress(ErrorMessage = "Email is not valid")]
    [Required(ErrorMessage = "Email is required")]
    [MaxLength(100, ErrorMessage = "Email must be less than 100 characters")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "Password is required")]
    [MaxLength(100, ErrorMessage = "Password must be less than 100 characters")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    public required string Password { get; set; }
}

public record UpdateUserDto
{
    [MaxLength(50, ErrorMessage = "Name must be less than 50 characters")]
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
    public string? Name { get; set; }

    [EmailAddress(ErrorMessage = "Email is not valid")]
    [MaxLength(100, ErrorMessage = "Email must be less than 100 characters")]
    public string? Email { get; set; }

    [MaxLength(100, ErrorMessage = "Password must be less than 100 characters")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    public string? Password { get; set; }
}

public record class AuthResDto
{
    public required string AccessToken { get; set; } = string.Empty;
    public required int ExpiresIn { get; set; }
    public required DateTime ExpiresAt { get; set; }
}

public record UserResDto
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required Role UserRole { get; set; }
    public int? UserTODOsCount { get; set; }
}
