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
        public int EmployeeId { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier for the type of leave.
        /// </summary>
        public int LeaveTypeId { get; set; }

        /// <summary>
        /// Start date of the leave.
        /// </summary>
        public DateOnly FromDate { get; set; }

        /// <summary>
        /// Day part for the start date (e.g., full day, first half, second half).
        /// </summary>
        public int FromLeaveDayPart { get; set; }

        /// <summary>
        /// End date of the leave.
        /// </summary>
        public DateOnly ToDate { get; set; }

        /// <summary>
        /// Day part for the end date (optional).
        /// </summary>
        public int? ToLeaveDayPart { get; set; }
    }
}
