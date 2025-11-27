using System.ComponentModel.DataAnnotations;

namespace HRMS_Domain.Models.DTOs.UserOnboarding
{
    /// <summary>
    /// DTO for representing candidate Date of Joining information
    /// </summary>
    public class CandidateDojDto
    {
        /// <summary>
        /// Candidate ID
        /// </summary>
        public string CandidateId { get; set; } = null!;

        /// <summary>
        /// Candidate Name
        /// </summary>
        public string Name { get; set; } = null!;

        /// <summary>
        /// Designation/Position
        /// </summary>
        public string Designation { get; set; } = null!;

        /// <summary>
        /// Offer Status
        /// </summary>
        public string OfferStatus { get; set; } = null!;

        /// <summary>
        /// Date of Joining
        /// </summary>
        [DataType(DataType.Date)]
        public DateOnly UpdateDOJ { get; set; }
    }
}