using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.Request
{
    /// <summary>
    /// Represents a request for performing bulk actions on leave transactions, such as approving or rejecting multiple leaves at once.
    /// </summary>
    public class BulkLeaveActionRequest
    {
        /// <summary>
        /// Gets or sets the list of leave transaction IDs to be acted upon in the bulk operation.
        /// </summary>
        [Required]
        [MinLength(1, ErrorMessage = "At least one leave transaction ID must be provided.")]
        public List<long> LeaveTransactionIds { get; set; } = [];
         
        /// <summary>
        /// Gets or sets the status to apply to the leave transactions (e.g., approved, rejected).
        /// </summary>
        [Required]
        [Range(1, 5, ErrorMessage = "Status must be a positive integer.")]
        public int Status { get; set; }

        /// <summary>
        /// Gets or sets the ID of the user performing the action.
        /// </summary>
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "ActionBy must be a positive integer.")]
        public int ActionBy { get; set; }
    }
}