using System;
using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.Masters
{
    /// <summary>
    /// Data Transfer Object for Employee Grade.
    /// </summary>
    public class EmployeeGradeDto
    {
        /// <summary>
        /// Gets or sets the unique identifier for the grade.
        /// </summary>
        public long GradeId { get; set; }

        /// <summary>
        /// Gets or sets the code for the grade.
        /// </summary>
        [Required(ErrorMessage = "Grade code is required.")]
        [StringLength(10, ErrorMessage = "Grade code cannot exceed 10 characters.")]
        public string GradeCode { get; set; } = null!;

        /// <summary>
        /// Gets or sets the name of the grade.
        /// </summary>
        [Required(ErrorMessage = "Grade name is required.")]
        [StringLength(100, ErrorMessage = "Grade name cannot exceed 100 characters.")]
        public string GradeName { get; set; } = null!;

        /// <summary>
        /// Gets or sets the description of the grade.
        /// </summary>
        [StringLength(250, ErrorMessage = "Description cannot exceed 250 characters.")]
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        [Required(ErrorMessage = "Company ID is required.")]
        public Guid? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the band identifier.
        /// </summary>
        [Required(ErrorMessage = "Band ID is required.")]
        [Range(1, long.MaxValue, ErrorMessage = "Band ID must be a positive number.")]
        public long? BandId { get; set; }

        /// <summary>
        /// Gets or sets the code representing the band. 
        /// </summary>
        public string? BandCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the grade is active.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who created the grade.
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the user who last edited the grade.
        /// </summary>
        public int? EditedBy { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the grade was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the grade was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the audit identifier.
        /// </summary>
        public long? AuditId { get; set; }
    }
}
