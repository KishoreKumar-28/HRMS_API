using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.Request
{
    /// <summary>
    /// Request model for rejecting a leave application.
    /// </summary>
    public class RejectLeaveRequest
    {
        /// <summary>
        /// Optional remarks for the leave rejection.
        /// </summary>
        [MaxLength(500, ErrorMessage = "Remarks cannot exceed {1} characters.")]
        public string? Remarks { get; set; }
    }
}
