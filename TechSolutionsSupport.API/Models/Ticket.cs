namespace TechSolutionsSupport.API.Models;

public class Ticket
{
    public Guid Id {get; set;} = Guid.NewGuid();
    public string Title {get; set;} = string.Empty;
    public string Description{get; set;} = string.Empty;
    public string Priority {get; set;} = "Medium";
    public string Status {get; set;} = "Open";
    public bool IsDeleted { get; set; } = false;
    public Guid CustomerId {get; set;}
    public Guid? AssignedAgentId {get; set;}
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
    public DateTime? UpdatedAt {get; set;}
    public DateTime? ResolvedAt {get; set;}
    public string? ResolutionMessage {get; set;}
}