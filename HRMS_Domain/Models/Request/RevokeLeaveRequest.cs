using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.Request
{
    /// <summary>
    /// Request model for revoking a leave application.
    /// </summary>
    public class RevokeLeaveRequest
    {
        /// <summary>
        /// Optional remarks for the leave revocation.
        /// </summary>
        [MaxLength(500, ErrorMessage = "Remarks cannot exceed {1} characters.")]
        public string? Remarks { get; set; }
    }
}
