using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace TechSolutionsSupport.API.DTOs;

public class UploadAttachmentDto
{
    [Required]
    public IFormFile File { get; set; } = null!;
}