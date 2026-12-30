using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TechSolutionsSupport.API.Validators;

public class MaxFileSizeAttribute : ValidationAttribute
{
    private readonly int _maxFIleSize;

    public MaxFileSizeAttribute(int maxFileSize)
    {
        _maxFIleSize = maxFileSize;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if(value is IFormFile file && file.Length > _maxFIleSize)
        {
            return new ValidationResult(
                $"File size cannot exceed {_maxFIleSize / (1024 * 1024)} MB."
            );
        }

        return ValidationResult.Success;
    }
}