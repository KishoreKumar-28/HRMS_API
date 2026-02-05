using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for employee offboarding information.
    /// </summary>
    public class EmployeeOffboardDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the offboard record.
        /// </summary>
        public long OffboardId { get; set; }

        /// <summary>
        /// Gets or sets the employee identifier.
        /// </summary>
        public int EmpId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        public Guid? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the date when the employee submitted their resignation.
        /// </summary>
        public DateOnly ResignationDate { get; set; }

        /// <summary>
        /// Gets or sets the exit type identifier.
        /// </summary>
        [Required(ErrorMessage = "Exit Type is required.")]
        public int ExitTypeId { get; set; }

        /// <summary>
        /// Gets or sets the exit reason identifier.
        /// </summary>
        [Required(ErrorMessage = "Exit Reason is required.")]
        public int ExitReasonId { get; set; }

        /// <summary>
        /// Gets or sets any remarks or comments provided by the employee during resignation.
        /// </summary>
        public string? EmployeeRemarks { get; set; }

        /// <summary>
        /// Gets or sets the personal email address of the employee for post-employment communication.
        /// </summary>
        public string PersonalEmail { get; set; } = null!;

        /// <summary>
        /// Gets or sets the personal contact number of the employee.
        /// </summary>
        public long PersonalNumber { get; set; }

        /// <summary>
        /// Gets or sets the end date requested by the employee for their employment.
        /// </summary>
        public DateOnly? RequestedEndDate { get; set; }

        /// <summary>
        /// Gets or sets the number of notice period days applicable for the employee.
        /// </summary>
        public int NoticeDays { get; set; }

        /// <summary>
        /// Gets or sets the calculated or final date when the employment will end.
        /// </summary>
        public DateOnly EmploymentEndDate { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who changed the employment end date.
        /// </summary>
        public int? EmploymentEndDateChangedBy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the notice period has been waived.
        /// </summary>
        public bool? IsNoticeWaived { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who changed the notice waiver status.
        /// </summary>
        public int? IsNoticeWaivedChangedBy { get; set; }

        /// <summary>
        /// Gets or sets the current status of the offboarding process (e.g., Initiated, InProgress, Completed).
        /// </summary>
        public string OffboardingStatus { get; set; } = null!;

        /// <summary>
        /// Gets or sets the URL of the relieving letter document.
        /// </summary>
        public string? RelievingLetterUrl { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the relieving letter was sent to the employee.
        /// </summary>
        public DateTime? RelievingLetterSentAt { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who sent the relieving letter.
        /// </summary>
        public int? RelievingLetterSentBy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this offboarding record is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who created this record.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who last edited this record.
        /// </summary>
        public int? EditedBy { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when this record was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when this record was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the audit log identifier associated with this record.
        /// </summary>
        public long? AuditId { get; set; }

        // Navigation Properties
        /// <summary>
        /// Gets or sets the employee name.
        /// </summary>
        public string? EmpName { get; set; }

        /// <summary>
        /// Gets or sets the exit type name.
        /// </summary>
        public string? ExitTypeName { get; set; }

        /// <summary>
        /// Gets or sets the exit reason name.
        /// </summary>
        public string? ExitReasonName { get; set; }

        /// <summary>
        /// Gets or sets the company name.
        /// </summary>
        public string? CompanyName { get; set; }
    }

}
