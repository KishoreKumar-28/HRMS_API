namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    /// <summary>
    /// DTO representing appointment status information for candidates in the onboarding process.
    /// </summary>
    public class AppointmentStatusDto
    {
        /// <summary>
        /// Gets or sets the MRF (Manpower Requisition Form) identifier.
        /// </summary>
        public int MrfId { get; set; }

        /// <summary>
        /// Gets or sets the position/role name for which the candidate is being hired.
        /// </summary>
        public string Position { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the candidate identifier.
        /// </summary>
        public int CandidateId { get; set; }

        /// <summary>
        /// Gets or sets the temporary user identifier for the candidate in the onboarding process.
        /// </summary>
        public int? TempUserId { get; set; }

        /// <summary>
        /// Gets or sets the candidate's full name.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the candidate's gender.
        /// </summary>
        public string Gender { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the profile view count or profile view status.
        /// </summary>
        public string ProfileView { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the hiring manager's decision status (e.g., Approved, Pending, Rejected).
        /// </summary>
        public string HiringManagerStatus { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the feedback provided during the interview or screening process.
        /// </summary>
        public string Feedback { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the overall appointment status (e.g., Offer Released, Joined, In Progress).
        /// </summary>
        public string AppointmentStatus { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the email address of the candidate.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the contact number of the candidate.
        /// </summary>
        public string ContactNumber { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the resume URL of the candidate.
        /// </summary>
        public string? ResumeUrl { get; set; }

        /// <summary>
        /// Gets or sets the date when the candidate record was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the date when the candidate record was last edited.
        /// </summary>
        public DateTime? EditedAt { get; set; }

        /// <summary>
        /// Gets or sets the post-offer/appointment letter URL for the candidate.
        /// </summary>
        public string? PostOfferUrl { get; set; }
    }
}
