namespace TechSolutionsSupport.API.DTOs;

public class TicketHistoryResponseDto
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Action { get; set; } = string.Empty;

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public DateTime CreatedAt { get; set; }
}