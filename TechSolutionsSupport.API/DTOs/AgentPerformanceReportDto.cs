namespace TechSolutionsSupport.API.DTOs;

public class AgentPerformanceReportDto
{
    public Guid AgentId { get; set; }

    public string AgentName { get; set; } = string.Empty;

    public int TotalAssignedTickets { get; set; }

    public int OpenTickets { get; set; }

    public int InProgressTickets { get; set; }

    public int ResolvedTickets { get; set; }

    public int ClosedTickets { get; set; }
}