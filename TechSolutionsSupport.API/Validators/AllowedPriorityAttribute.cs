using System.ComponentModel.DataAnnotations;

namespace TechSolutionsSupport.API.Validators;

public class AllowedPriorityAttribute : ValidationAttribute
{
    private readonly string[] _allowedPriorities =
    {
        "Low",
        "Medium",
        "High",
        "Critical"
    };

    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        if (value is string priority &&
            !_allowedPriorities.Contains(priority))
        {
            return new ValidationResult(
                "Priority must be Low, Medium, High or Critical."
            );
        }

        return ValidationResult.Success;
    }
}