using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    /// <summary>
    /// Request DTO for creating workforce from candidate during onboarding process.
    /// </summary>
    public class CreateWorkforceFromCandidateRequest
    {
        /// <summary>
        /// Candidate ID to create workforce user from.
        /// </summary>
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "CandidateId must be a positive number.")]
        public int CandidateId { get; set; }

        /// <summary>
        /// Optional overrides for specific fields during workforce creation.
        /// If not provided, values will be fetched from candidate data.
        /// </summary>
        public WorkforceOverrides? Overrides { get; set; }
    }

    /// <summary>
    /// Optional overrides for workforce creation.
    /// </summary>
    public class WorkforceOverrides
    {
        /// <summary>
        /// Override employee code (if different from candidate)
        /// </summary>
        public string? UserName { get; set; }

        /// <summary>
        /// Override work email (if different from candidate)
        /// </summary>
        public string? Email { get; set; }

        /// <summary>
        /// Override reporting manager
        /// </summary>
        public int? ReportingTo { get; set; }

        /// <summary>
        /// Override shift assignment
        /// </summary>
        public short? ShiftId { get; set; }

        /// <summary>
        /// Override team assignment
        /// </summary>
        public short? TeamId { get; set; }

        /// <summary>
        /// Override branch assignment
        /// </summary>
        public short? BranchId { get; set; }

        /// <summary>
        /// Override department assignment
        /// </summary>
        public short? DepartmentId { get; set; }

        /// <summary>
        /// Override role assignment
        /// </summary>
        public short? RoleId { get; set; }

        /// <summary>
        /// Override grade assignment
        /// </summary>
        public short? GradeId { get; set; }

        /// <summary>
        /// Reason for creating this workforce entry
        /// </summary>
        public string? ReasonToEdit { get; set; }
    }

    /// <summary>
    /// Response DTO for workforce creation.
    /// </summary>
    public class CreateWorkforceResponse
    {
        /// <summary>
        /// The newly created user ID.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// The temp user ID.
        /// </summary>
        public int TempUserId { get; set; }

        /// <summary>
        /// HTTP status code for the response (e.g., 201 for created, 409 for conflict/duplicate).
        /// </summary>
        public int StatusCode { get; set; } = 201;

        /// <summary>
        /// Success message.
        /// </summary>
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Number of experience records saved as previous employment.
        /// </summary>
        public int ExperienceRecordsSaved { get; set; }

        /// <summary>
        /// Indicates whether personal data was saved successfully.
        /// </summary>
        public bool PersonalDataSaved { get; set; }

        /// <summary>
        /// Created user basic details.
        /// </summary>
        public CreatedUserDetails? UserDetails { get; set; }
    }

    /// <summary>
    /// Basic user details for the response.
    /// </summary>
    public class CreatedUserDetails
    {
        /// <summary>
        /// User ID.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// User name.
        /// </summary>
        public string UserName { get; set; } = string.Empty;

        /// <summary>
        /// Email address.
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Company ID.
        /// </summary>
        public Guid CompanyId { get; set; }

        /// <summary>
        /// Joining date.
        /// </summary>
        public DateOnly? JoiningDate { get; set; }
    }
}