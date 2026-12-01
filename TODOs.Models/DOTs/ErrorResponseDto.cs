namespace TODOs.Models.DOTs;

public record ErrorResponseDto
{
    public required string Message { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
}
