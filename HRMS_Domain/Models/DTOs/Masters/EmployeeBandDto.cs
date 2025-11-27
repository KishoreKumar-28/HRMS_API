using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.Masters
{
    /// <summary>
    /// Data Transfer Object for Employee Band.
    /// </summary>
    public class EmployeeBandDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the band.
        /// </summary>
        public long BandId { get; set; }

        /// <summary>
        /// Gets or sets the name of the band.
        /// </summary>
        [Required(ErrorMessage = "Band name is required.")]
        [StringLength(100, ErrorMessage = "Band name cannot exceed 100 characters.")]
        public string BandName { get; set; } = null!;

        /// <summary>
        /// Gets or sets the code for the band.
        /// </summary>
        [Required(ErrorMessage = "Band code is required.")]
        [StringLength(20, ErrorMessage = "Band code cannot exceed 20 characters.")]
        public string BandCode { get; set; } = null!;

        /// <summary>
        /// Gets or sets the description of the band.
        /// </summary>
        [StringLength(250, ErrorMessage = "Description cannot exceed 250 characters.")]
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the minimum salary for the band.
        /// </summary>
        [Range(0, double.MaxValue, ErrorMessage = "Minimum salary must be a positive value.")]
        public decimal? MinSalary { get; set; }

        /// <summary>
        /// Gets or sets the maximum salary for the band.
        /// </summary>
        [Range(0, double.MaxValue, ErrorMessage = "Maximum salary must be a positive value.")]
        public decimal? MaxSalary { get; set; }

        /// <summary>
        /// Gets or sets the company identifier associated with the band.
        /// </summary>
        [Required(ErrorMessage = "Company ID is required.")]
        public Guid? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the band is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the user ID who created the band.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the user ID who last edited the band.
        /// </summary>
        public int? EditedBy { get; set; }

        /// <summary>
        /// Gets or sets the creation date and time of the band.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the last updated date and time of the band.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the audit log identifier for the band.
        /// </summary>
        public long? AuditId { get; set; }
    }
}
