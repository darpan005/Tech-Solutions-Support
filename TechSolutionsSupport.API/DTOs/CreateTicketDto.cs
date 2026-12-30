using System.ComponentModel.DataAnnotations;
using TechSolutionsSupport.API.Validators;

namespace TechSolutionsSupport.API.DTOs;

public class CreateTicketDto
{
    [Required(ErrorMessage = "Title is required")]
    [MinLength(5,ErrorMessage ="Title must be at least 5 Characters.")]
    [MaxLength(100, ErrorMessage ="Title cannot Exceed 100 Characters.")]
    public string Title {get; set;} = string.Empty;

    [Required(ErrorMessage ="Description is required ")]
    [MinLength(10, ErrorMessage = "Description must be at least 10 characters.")]
    public string Description {get; set;} = string.Empty;


    [Required(ErrorMessage = "Priority is required.")]
    [AllowedPriority]
    public string Priority {get; set;} = "Medium";
}