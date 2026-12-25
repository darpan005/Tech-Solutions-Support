namespace TechSolutionsSupport.API.DTOs;

public class AdminDashboardDto
{
    public int TotalTickets { get; set; }

    public int OpenTickets { get; set; }

    public int InProgressTickets { get; set; }

    public int WaitingForCustomerTickets { get; set; }

    public int ResolvedTickets { get; set; }

    public int ClosedTickets { get; set; }

    public int UnassignedTickets { get; set; }

    public int TotalCustomers { get; set; }

    public int TotalAgents { get; set; }
    
}