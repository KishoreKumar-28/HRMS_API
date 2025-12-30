namespace HRMS_Domain.Models.DTOs.EmployeeOffboarding
{
    /// <summary>
    /// Data transfer object for exit type with associated reasons.
    /// </summary>
    public class OffboardExitTypeWithReasonsDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the exit type.
        /// </summary>
        public int ExitTypeId { get; set; }

        /// <summary>
        /// Gets or sets the name of the exit type.
        /// </summary>
        public string ExitTypeName { get; set; } = null!;

        /// <summary>
        /// Gets or sets the short code for the exit type.
        /// </summary>
        public string ShortCode { get; set; } = null!;

        /// <summary>
        /// Gets or sets the list of exit reasons associated with this exit type.
        /// </summary>
        public List<ExitReasonSummaryDto> Reasons { get; set; } = new();
    }

    /// <summary>
    /// Summary information for an exit reason.
    /// </summary>
    public class ExitReasonSummaryDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the exit reason.
        /// </summary>
        public int ExitReasonId { get; set; }

        /// <summary>
        /// Gets or sets the name of the exit reason.
        /// </summary>
        public string ExitReasonName { get; set; } = null!;
    }
}
