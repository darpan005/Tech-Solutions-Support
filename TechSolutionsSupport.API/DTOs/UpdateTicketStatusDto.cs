using System.ComponentModel.DataAnnotations;

namespace TechSolutionsSupport.API.DTOs;

public class UpdateTicketStatusDto
{

    [Required]
    public string Status{get; set;} = string.Empty;
}