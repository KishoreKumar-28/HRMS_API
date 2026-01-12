namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    /// <summary>
    /// DTO representing candidate MRF information with workforce tracking for onboarding.
    /// </summary>
    public class CandidateMrfDto
    {
        /// <summary>
        /// Gets or sets the MRF (Manpower Requisition Form) identifier.
        /// </summary>
        public string MrfId { get; set; } = null!;

        /// <summary>
        /// Gets or sets the MRF (Manpower Requisition Form) name.
        /// </summary>
        public string MrfNumber { get; set; } = null!;

        /// <summary>
        /// Gets or sets the position/role name for which the candidate is being hired.
        /// </summary>
        public string Position { get; set; } = null!;

        /// <summary>
        /// Gets or sets the hub/branch location.
        /// </summary>
        public string HubLocation { get; set; } = null!;

        /// <summary>
        /// Gets or sets the candidate identifier.
        /// </summary>
        public string CandidateId { get; set; } = null!;

        /// <summary>
        /// Gets or sets the candidate's full name.
        /// </summary>
        public string CandidateName { get; set; } = null!;

        /// <summary>
        /// Gets or sets a value indicating whether a permanent workforce record has been created for this candidate.
        /// </summary>
        public bool IsWorkforceCreated { get; set; }

        /// <summary>
        /// Gets or sets the permanent workforce (User) ID if the candidate has been onboarded.
        /// </summary>
        public int? WorkforceId { get; set; }
        
        /// <summary>
        /// Gets or sets the unique employee code assigned to the workforce member.
        /// </summary>

        public string? WorkforceEmployeeCode { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the permanent workforce record was created.
        /// </summary>
        public DateTime? WorkforceCreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the user ID of the person who created the permanent workforce record.
        /// </summary>
        public int? WorkforceCreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the candidate record was created (for ordering purposes).
        /// </summary>
        public DateTime? CreatedAt { get; set; }
    }
}
