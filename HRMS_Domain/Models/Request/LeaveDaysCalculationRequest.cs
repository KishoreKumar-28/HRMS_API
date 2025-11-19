using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.Request
{
    /// <summary>
    /// Request model for calculating leave days for an employee.
    /// </summary>
    public class LeaveDaysCalculationRequest
    {
        /// <summary>
        /// Employee ID for whom leave days are to be calculated.
        /// </summary>
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "EmployeeId must be greater than 0.")]
        public int EmployeeId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier for the type of leave.
        /// </summary>
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "LeaveTypeId must be greater than 0.")]
        public int LeaveTypeId { get; set; }

        /// <summary>
        /// Start date of the leave.
        /// </summary>
        [Required]
        public DateOnly FromDate { get; set; }

        /// <summary>
        /// Day part for the start date (e.g., full day, first half, second half).
        /// </summary>
        [Required]
        [Range(0, 3, ErrorMessage = "FromLeaveDayPart must be between {1} and {2}.")]
        public int FromLeaveDayPart { get; set; }

        /// <summary>
        /// End date of the leave.
        /// </summary>
        [Required]
        public DateOnly ToDate { get; set; }

        /// <summary>
        /// Day part for the end date (optional).
        /// </summary>
        [Range(0, 3, ErrorMessage = "ToLeaveDayPart must be between {1} and {2}.")]
        public int? ToLeaveDayPart { get; set; }
    }
}
