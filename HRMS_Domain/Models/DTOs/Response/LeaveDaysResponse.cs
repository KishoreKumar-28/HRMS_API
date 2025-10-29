namespace HRMS_Domain.Models.DTOs.Response
{
    /// <summary>
    /// Represents the response for leave days calculation, including employee, company, leave period, and calculated days.
    /// </summary>
    public class LeaveDaysResponse
    {
        /// <summary>
        /// Gets or sets the employee ID.
        /// </summary>
        public int EmpId { get; set; }

        /// <summary>
        /// Gets or sets the employee name.
        /// </summary>
        public string? EmployeeName { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier for the type of leave.
        /// </summary>
        public int LeaveTypeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the leave type.
        /// </summary>
        public string? LeaveTypeName { get; set; }

        /// <summary>
        /// Gets or sets the start date of the leave.
        /// </summary>
        public DateOnly FromDate { get; set; }

        /// <summary>
        /// Gets or sets the day part for the start date (e.g., full day, first half, second half).
        /// </summary>
        public int FromLeaveDayPart { get; set; }

        /// <summary>
        /// Gets or sets the name of the day part for the start date (e.g., "Full Day", "First Half", "Second Half").
        /// </summary>
        public string? FromLeaveDayPartName { get; set; }

        /// <summary>
        /// Gets or sets the end date of the leave.
        /// </summary>
        public DateOnly ToDate { get; set; }

        /// <summary>
        /// Gets or sets the day part for the end date (optional).
        /// </summary>
        public int? ToLeaveDayPart { get; set; }

        /// <summary>
        /// Gets or sets the name of the day part for the end date (e.g., "Full Day", "First Half", "Second Half").
        /// </summary>
        public string? ToLeaveDayPartName { get; set; }

        /// <summary>
        /// Gets or sets the total number of calendar days in the leave period.
        /// </summary>
        public decimal TotalCalendarDays { get; set; }

        /// <summary>
        /// Gets or sets the total number of leave days (excluding holidays and weekly offs).
        /// </summary>
        public decimal TotalLeaveDays { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the leave is classified as a "sandwich leave."
        /// </summary>
        public bool IsSandwichLeave { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the leave request exceeds the available leave balance.
        /// </summary>
        public bool IsExceedingBalance { get; set; }

        /// <summary>
        /// Gets or sets the number of leave days that exceed the available balance.
        /// </summary>
        public decimal ExceedingDays { get; set; }
    }
}
