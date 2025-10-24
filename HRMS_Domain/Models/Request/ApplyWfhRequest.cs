using HRMS_Domain.Utilities.Validation;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.Request
{
    /// <summary>
    /// Represents a request to apply for Work From Home (WFH).
    /// </summary>
    public class ApplyWfhRequest
    {
        /// <summary>
        /// Gets or sets the employee ID of the applicant.
        /// </summary>
        [Required(ErrorMessage = "Employee ID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Employee ID must be a positive value.")]
        public int EmpId { get; set; }

        /// <summary>
        /// Gets or sets the start date of the WFH period.
        /// </summary>
        [Required(ErrorMessage = "From Date is required.")]
        public DateOnly FromDate { get; set; }

        /// <summary>
        /// Gets or sets the day part for the start date (1: Full day, 2: First half, 3: Second half) for WFH.
        /// </summary>
        [Required(ErrorMessage = "From Leave Day Part is required.")]
        [Range(1, 3, ErrorMessage = "From Leave Day Part must be a valid value.")]
        public int FromLeaveDayPart { get; set; }

        /// <summary>
        /// Gets or sets the end date of the WFH period.
        /// </summary>
        [Required(ErrorMessage = "To Date is required.")]
        public DateOnly ToDate { get; set; }

        /// <summary>
        /// Gets or sets the day part for the end date (1: Full day, 2: First half, 3: Second half) for WFH. Optional.
        /// </summary>
        [Range(1, 3, ErrorMessage = "To Leave Day Part must be a valid value.")]
        public int? ToLeaveDayPart { get; set; }

        /// <summary>
        /// Gets or sets the total number of WFH days requested.
        /// </summary>
        [Required(ErrorMessage = "Number of Days is required.")]
        [Range(0.5, 365, ErrorMessage = "Number of Days must be between {1} and {2}.")]
        public decimal NumberOfDays { get; set; }

        /// <summary>
        /// Gets or sets the reason for the WFH application.
        /// </summary>
        [Required(ErrorMessage = "WFH Reason is required.")]
        [MinLength(3, ErrorMessage = "WFH Reason must be at least {1} characters long.")]
        [MaxLength(200, ErrorMessage = "WFH Reason cannot exceed {1} characters.")]
        public string Wfhreason { get; set; } = null!;

        /// <summary>
        /// Gets or sets additional remarks for the WFH application. Optional.
        /// </summary>
        [MaxLength(500, ErrorMessage = "Remarks cannot exceed {1} characters.")]
        public string? Remarks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the WFH is for medical reasons.
        /// </summary>
        [Required(ErrorMessage = "Is Medical Leave flag is required.")]
        public bool IsMedical { get; set; }

        /// <summary>
        /// Gets or sets the document supporting the WFH application.
        /// <para>
        /// <b>Optional:</b> Required only if <see cref="IsMedical"/> is <c>true</c>.
        /// </para>
        /// <para>
        /// <b>Validation:</b>
        /// <list type="bullet">
        /// <item>Accepted file types: PDF, JPG, JPEG, PNG.</item>
        /// <item>Maximum file size: 2 MB.</item>
        /// <item>Required for medical WFH applications.</item>
        /// </list>
        /// </para>
        /// </summary>
        public string? WfhreasonDocument { get; set; }

        /// <summary>
        /// Gets or sets the emergency contact details for WFH. Optional.
        /// </summary>
        public string? EmergencyContact { get; set; } = null!;
    }
}
