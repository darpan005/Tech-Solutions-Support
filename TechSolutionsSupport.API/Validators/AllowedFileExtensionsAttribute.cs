using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace TechSolutionsSupport.API.Validators;

public class AllowedFileExtensionsAttribute : ValidationAttribute
{
    private readonly string[] _allowedExtension =
    {
        ".pdf",
        ".jpg",
        ".jpeg",
        ".png"
    };

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!_allowedExtension.Contains(extension))
            {
                return new ValidationResult(
                    "Only PDF, JPG, JPEG and PNG files are allowed."
                );
            }

        }

        return ValidationResult.Success;
    }
}