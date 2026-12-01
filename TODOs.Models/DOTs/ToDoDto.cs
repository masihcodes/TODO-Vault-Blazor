using System.ComponentModel.DataAnnotations;
using TODOs.Models.Enums;

namespace TODOs.Models.DOTs;

public record CreateToDoDto
{
    [Required(ErrorMessage = "Task is required")]
    [MaxLength(100, ErrorMessage = "Task must be less than 100 characters")]
    [MinLength(10, ErrorMessage = "Task must be at least 10 characters")]
    public required string Task { get; set; }

    [EnumDataType(typeof(Status))]
    public Status Status { get; set; } = Status.Pending;

    public DateTimeOffset DueAt { get; set; } = DateTimeOffset.UtcNow;
}


public record UpdateToDoDto
{
    public required Guid Id { get; set; }

    [MaxLength(100, ErrorMessage = "Task must be less than 100 characters")]
    [MinLength(10, ErrorMessage = "Task must be at least 10 characters")]
    public string? Task { get; set; }

    [EnumDataType(typeof(Status))]
    public Status? Status { get; set; }

    public DateTimeOffset? DueAt { get; set; }
}

public record ToDoResDto
{
    public required Guid Id { get; set; }
    public required string Task { get; set; }
    public Status Status { get; set; } = Status.Pending;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset DueAt { get; set; } = DateTimeOffset.UtcNow;
}

public record PagedResDto<T>
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
    public List<T> Data { get; set; } = [];
}

public record ToDoFilterDto
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Search { get; set; }

    [EnumDataType(typeof(Status))]
    public Status? Status { get; set; }

    [EnumDataType(typeof(SortBy))]                      // [Range(typeof(SortBy), "Id", "DueAt", ErrorMessage = "Invalid SortBy")]
    public SortBy SortBy { get; set; } = SortBy.Id;

    public DateTimeOffset? DueAt { get; set; }
}