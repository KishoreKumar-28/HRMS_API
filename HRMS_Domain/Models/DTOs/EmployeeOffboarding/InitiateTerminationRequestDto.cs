namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Request payload for initiating employee termination in the offboarding module.
    /// </summary>
    public class InitiateTerminationRequestDto
    {
        /// <summary>
        /// Employee ID to be terminated.
        /// </summary>
        public int EmpId { get; set; }

        /// <summary>
        /// Exit type ID (should correspond to Termination).
        /// </summary>
        public int ExitTypeId { get; set; }

        /// <summary>
        /// Termination reason ID.
        /// </summary>
        public int ExitReasonId { get; set; }

        /// <summary>
        /// Effective date of termination.
        /// </summary>
        public DateOnly EffectiveDate { get; set; }

        /// <summary>
        /// Additional remarks for termination.
        /// </summary>
        public string? Remarks { get; set; }
    }
}
