using System.ComponentModel.DataAnnotations;

namespace TechSolutionsSupport.API.DTOs;

public class UpdateUserStatusDto
{
    [Required]
    public bool IsActive { get; set; }
}