using System.ComponentModel.DataAnnotations;

namespace TechSolutionsSupport.API.DTOs;

public class CreateTicketDto
{
    [Required]
    [MaxLength(100)]
    public string Title {get; set;} = string.Empty;

    [Required]
    public string Description {get; set;} = string.Empty;

    [Required]
    public string Priority {get; set;} = "Medium";
}