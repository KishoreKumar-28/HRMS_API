using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.WFHManagement
{
    /// <summary>
    /// Represents a request for performing bulk actions on work from home transactions, such as approving or rejecting multiple requests at once.
    /// </summary>
    public class BulkWFHActionRequest
    {
        /// <summary>
        /// Gets or sets the list of work from home transaction IDs to be acted upon in the bulk operation.
        /// </summary>
        public List<long> WfhTransactionIds { get; set; } = new List<long>();

        /// <summary>
        /// Gets or sets the status to apply to the work from home transactions (e.g., approved, rejected).
        /// </summary>
        [Required]
        [Range(1, 5, ErrorMessage = "Status must be a positive integer.")]
        public int Status { get; set; }

    }
}
}
