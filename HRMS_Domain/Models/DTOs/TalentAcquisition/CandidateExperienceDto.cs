using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.TalentAcquisition
{
    public class CandidateExperienceDto
    {
        public int ExperienceId { get; init; }
        public string? Experience { get; init; }
        public string? JobTitle { get; init; }
        public string? CompanyName { get; init; }
        public DateOnly? StartDate { get; init; }
        public DateOnly? EndDate { get; init; }
        public string? Address { get; init; }
        public string? ContactInfo { get; init; }
        public int CandidateId { get; init; }
        public int CreatedBy { get; init; }
        public int? EditedBy { get; init; }
        public DateTime CreatedAt { get; init; }
        public DateTime? EditedAt { get; init; }
        public bool IsActive { get; init; }
    }

    public class CreateCandidateExperienceDto
    {
        public string? Experience { get; init; }
        public string? JobTitle { get; init; }
        public string? CompanyName { get; init; }
        public DateOnly? StartDate { get; init; }
        public DateOnly? EndDate { get; init; }
        public string? Address { get; init; }
        public string? ContactInfo { get; init; }
        public int CandidateId { get; init; }
       
    }

    public class UpdateCandidateExperienceDto
    {
        public string? Experience { get; init; }
        public string? JobTitle { get; init; }
        public string? CompanyName { get; init; }
        public DateOnly? StartDate { get; init; }
        public DateOnly? EndDate { get; init; }
        public string? Address { get; init; }
        public string? ContactInfo { get; init; }
       
    }
}
