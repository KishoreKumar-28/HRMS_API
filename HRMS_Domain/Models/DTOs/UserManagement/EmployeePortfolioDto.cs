using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.UserManagement
{
    public sealed class EmployeePortfolioDto
    {
        public PersonalInfoDto PersonalInfo { get; set; }
        public CurrentJobInfoDto CurrentJobInfo { get; set; }
        public ExperienceSummaryDto ExperienceSummary { get; set; }
        public List<PreviousEmploymentGetDto> PreviousEmployment { get; set; }
        public List<JobTrackingDto> JobTracking { get; set; }  
    }

    public sealed class PersonalInfoDto
    {
        public int UserId { get; set; }
        public string EmployeeCode { get; set; }
        public string FullName { get; set; }
        public DateOnly DateOfJoining { get; set; }
        public DateOnly? DateOfRetirement { get; set; }
        public string EmploymentStatus { get; set; }
    }

    public sealed class CurrentJobInfoDto
    {
        public DateOnly? DateOfJoining { get; set; }
        public string? LegalEntity { get; set; }
        public string? Department { get; set; }
        public string? Role { get; set; }
        public string? Designation { get; set; }
        public string? HubLocation { get; set; }
        public string? EmploymentStatus { get; set; }
        public ManagerInfoDto? ReportingManager { get; set; }
        public string? CompanyAddress { get; set; }
    }

    public sealed class ManagerInfoDto
    {
        public int ManagerId { get; set; }
        public string ManagerName { get; set; }
    }

    public sealed class ExperienceSummaryDto
    {
        public string CurrentExperience { get; set; }
        public string PreviousExperience { get; set; }
        public string TotalExperience { get; set; }
        public string GroupExperience { get; set; }
        public DateOnly? TraineeStart { get; set; }
        public DateOnly? PermanentStart { get; set; }
        public DateOnly? DateOfJoiningGroup { get; set; } 
        public string NoticePeriod { get; set; } = "90 Days"; 
    }

    public sealed class PreviousEmploymentGetDto
    {
        public string Company { get; set; }
        public string? Role { get; set; }
        public DateOnly From { get; set; }
        public DateOnly? To { get; set; }
        public string? Location { get; set; }
        public string? FunctionalArea { get; set; }
        public double? LastCTC { get; set; }
    }
    public sealed class JobTrackingDto
    {
        public DateOnly EffectiveFrom { get; set; }
        public string ReasonForMovement { get; set; }
        public string LegalEntity { get; set; }
        public string Department { get; set; }
        public string Role { get; set; }
        public string Designation { get; set; }
        public string HubLocation { get; set; }
        public string EmploymentStatus { get; set; }
    }

}
