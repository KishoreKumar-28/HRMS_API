using System;
using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Utilities.Validation
{
    /// <summary>
    /// Custom validation attribute to enforce a required field conditionally.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class RequiredIfAttribute : ValidationAttribute
    {
        private readonly string _dependentProperty;
        private readonly object _targetValue;

        public RequiredIfAttribute(string dependentProperty, object targetValue)
        {
            _dependentProperty = dependentProperty;
            _targetValue = targetValue;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var dependentProperty = validationContext.ObjectType.GetProperty(_dependentProperty);
            if (dependentProperty == null)
            {
                return new ValidationResult($"Property '{_dependentProperty}' not found.");
            }

            var dependentValue = dependentProperty.GetValue(validationContext.ObjectInstance);
            if (dependentValue != null && dependentValue.Equals(_targetValue))
            {
                if (value == null)
                {
                    return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} is required.");
                }
            }

            return ValidationResult.Success;
        }
    }
}
