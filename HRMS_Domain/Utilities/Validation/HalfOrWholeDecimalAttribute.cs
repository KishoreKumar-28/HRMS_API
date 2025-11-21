using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Utilities.Validation
{
    /// <summary>
    /// Custom validation attribute to enforce that a decimal value is either a whole number or a half (e.g., 1.0, 1.5, 2.0, 2.5).
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class HalfOrWholeDecimalAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success; // Handle [Required] separately
            }

            if (decimal.TryParse(value.ToString(), out var number))
            {
                // Multiply by 2 and check if it's a whole number
                var doubled = number * 2;
                if (doubled == Math.Floor(doubled))
                {
                    return ValidationResult.Success;
                }
            }

            return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} must be a whole number or a half value (e.g., 1.0, 1.5, 2.0).");
        }
    }
}
