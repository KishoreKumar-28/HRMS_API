namespace HRMS_Domain.Models.DTOs.LeaveManagement
{
    /// <summary>
    /// Data Transfer Object representing a marital status.
    /// </summary>
    public class MaritalStatusDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the marital status.
        /// </summary>
        public int MaritalStatusId { get; set; }

        /// <summary>
        /// Gets or sets the name of the marital status.
        /// </summary>
        public string StatusName { get; set; } = string.Empty;
    }
}
