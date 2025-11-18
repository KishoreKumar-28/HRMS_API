using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.Request
{
    /// <summary>
    /// Represents a request to credit leave for an employee.
    /// </summary>
    public class CreditLeaveRequest
    {
        /// <summary>
        /// Gets or sets the employee ID for whom the leave is to be credited.
        /// </summary>
        /// <remarks>
        /// Must be greater than 0.
        /// </remarks>
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "EmpId must be greater than 0.")]
        public int EmpId { get; set; }
    }
}
