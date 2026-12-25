using System.ComponentModel.DataAnnotations;

namespace TechSolutionsSupport.API.DTOs;

public class ResolvedTicketDto
{
    [Required]
    public string ResolutionMessage {get; set;}= string.Empty;
}