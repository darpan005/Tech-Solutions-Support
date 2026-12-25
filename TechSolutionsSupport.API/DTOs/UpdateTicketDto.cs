using System.ComponentModel.DataAnnotations;

namespace TechSolutionsSupport.API.DTOs;

public class UpdateTicketDto
{
    [Required]
    [MaxLength(100)]
    public string Title {get; set;}=string.Empty;

    [Required]
    public string Description {get; set;}= string.Empty;


    [Required]
    [MaxLength(50)]
    public string Priority {get; set;} = "Medium";
}