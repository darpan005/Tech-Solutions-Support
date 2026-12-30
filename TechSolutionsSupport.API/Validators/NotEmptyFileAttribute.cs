using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace TechSolutionsSupport.API.Validators;

public class NotEmptyFileAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        if (value is IFormFile file && file.Length == 0)
        {
            return new ValidationResult("File cannot be empty.");
        }

        return ValidationResult.Success;
    }
}