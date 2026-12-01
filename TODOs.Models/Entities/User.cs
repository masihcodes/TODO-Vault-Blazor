using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TODOs.Models.Enums;

namespace TODOs.Models.Entities;

[Table("users")]
public record User
{
    [Key]
    [Column("id")]
    public required Guid Id { get; set; }

    [Column("name")]
    [Required(ErrorMessage = "Name is required")]
    [MaxLength(50, ErrorMessage = "Name must be less than 50 characters")]
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
    public required string Name { get; set; }

    [Column("email")]
    [EmailAddress(ErrorMessage = "Email is not valid")]
    [Required(ErrorMessage = "Email is required")]
    [MaxLength(100, ErrorMessage = "Email must be less than 100 characters")]
    public required string Email { get; set; }

    [Column("password")]
    [Required(ErrorMessage = "Password is required")]
    [MaxLength(100, ErrorMessage = "Password must be less than 100 characters")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    public required string Password { get; set; }

    [Column("role")]
    [Required(ErrorMessage = "Role is required")]
    public required Role Role { get; set; } = Role.User;

    [Column("created_at")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("updated_at")]
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;


    // Navigation properties
    public ICollection<Todo> ToDos { get; set; } = [];
}