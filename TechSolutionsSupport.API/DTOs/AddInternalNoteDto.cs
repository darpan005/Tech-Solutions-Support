using System.ComponentModel.DataAnnotations;

namespace TechSolutionsSupport.API.DTOs;

public class AddInternalNoteDto
{
    [Required]
    [MaxLength(2000)]
    public string Note { get; set; } = string.Empty;
}