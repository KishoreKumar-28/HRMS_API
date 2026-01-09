using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.Request
{
    /// <summary>
    /// Request model for approving a work-from-home application.
    /// </summary>
    public class ApproveWfhRequest
    {
        /// <summary>
        /// Optional remarks for the work-from-home approval.
        /// </summary>
        [MaxLength(500, ErrorMessage = "Remarks cannot exceed {1} characters.")]
        public string? Remarks { get; set; }
    }
}
