using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.Request
{
    /// <summary>
    /// Request model for approving a leave application.
    /// </summary>
    public class ApproveLeaveRequest
    {
        /// <summary>
        /// Optional remarks for the leave approval.
        /// </summary>
        [MaxLength(500, ErrorMessage = "Remarks cannot exceed {1} characters.")]
        public string? Remarks { get; set; }
    }
}
