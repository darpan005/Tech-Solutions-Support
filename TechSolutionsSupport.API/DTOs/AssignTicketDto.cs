using System.ComponentModel.DataAnnotations;

namespace TechSolutionsSupport.API.DTos;

public class AssignTicketDto
{
    [Required]
    public Guid AgentId{get; set;}
}