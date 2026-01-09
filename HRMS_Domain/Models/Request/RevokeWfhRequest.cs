using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.Request
{
    /// <summary>
    /// Request model for revoking a work-from-home application.
    /// </summary>
    public class RevokeWfhRequest
    {
        /// <summary>
        /// Optional remarks for the work-from-home revocation.
        /// These remarks will be appended to any existing remarks.
        /// </summary>
        [MaxLength(500, ErrorMessage = "Remarks cannot exceed {1} characters.")]
        public string? Remarks { get; set; }
    }
}
