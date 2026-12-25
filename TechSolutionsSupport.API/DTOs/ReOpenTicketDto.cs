using System.ComponentModel.DataAnnotations;

namespace TechSolutionsSupport.API.DTOs;

public class ReopenTicketDto
{
    [Required]
    public string Reason { get; set; } = string.Empty;
}