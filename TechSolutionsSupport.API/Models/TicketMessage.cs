namespace TechSolutionsSupport.API.Models;

public class TicketMessage
{
    public Guid Id {get; set;} = Guid.NewGuid();
    public Guid TicketId {get; set;}
    public Guid SenderId { get; set;}
    public String Message {get; set;} = string.Empty;
    public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
}