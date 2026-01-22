using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    public sealed class LeaveBalanceRecalculationRequestDto : IValidatableObject
    {
        [Range(2000, 2100, ErrorMessage = "Year must be between 2000 and 2100.")]
        public int Year { get; set; }

        [Required(ErrorMessage = "companyId is required.")]
        public Guid CompanyId { get; set; }

        [MaxLength(50)]
        public string? EmpCode { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "empId must be greater than zero when provided.")]
        public int? EmpId { get; set; }

		[Required(ErrorMessage = "leaveTypeCode is required.")]
		[MaxLength(20, ErrorMessage = "leaveTypeCode is too long.")]
		public string LeaveTypeCode { get; set; } = string.Empty;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!string.IsNullOrWhiteSpace(EmpCode) && EmpId.HasValue)
            {
                yield return new ValidationResult(
                    "Provide either empCode or empId (not both).",
                    new[] { nameof(EmpCode), nameof(EmpId) });
            }
        }
    }
}
