using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TODOs.Models.Enums;


namespace TODOs.Models.Entities;




[Table("todos")]
public record Todo
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("id")]
    public required Guid Id { get; set; }

    [Column("task")]
    [Required(ErrorMessage = "Task is required")]
    [MaxLength(100, ErrorMessage = "Task must be less than 100 characters")]
    [MinLength(10, ErrorMessage = "Task must be at least 10 characters")]
    public required string Task { get; set; }

    [Column("status")]
    public Status Status { get; set; } = Status.Pending;

    [Column("created_at")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("updated_at")]
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("due_at")]
    public DateTimeOffset DueAt { get; set; } = DateTimeOffset.UtcNow;

    [Column("user_id")]
    public required Guid UserId { get; set; }

    public User User { get; set; } = null!; // Navigation Property
}
