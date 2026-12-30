using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using TechSolutionsSupport.API.Validators;

namespace TechSolutionsSupport.API.DTOs;

public class UploadAttachmentDto
{
    [Required]
    [MaxFileSize(5 * 1024 * 1024)]
    [AllowedFileExtensions]
    [NotEmptyFile]
    public IFormFile File { get; set; } = null!;
}