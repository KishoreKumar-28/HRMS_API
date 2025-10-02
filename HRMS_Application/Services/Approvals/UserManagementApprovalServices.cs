using HRMS_Application.Interfaces.Approvals;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserManagement.CertificationCourse;
using HRMS_Application.Interfaces.UserManagement.CoreSkillsService;
using HRMS_Application.Interfaces.UserManagement.EmployeeAchievementService;
using HRMS_Application.Interfaces.UserManagement.EmployeeBankInfoService;
using HRMS_Application.Interfaces.UserManagement.EmployeeReferenceService;
using HRMS_Application.Services.UserManagement;
using HRMS_Application.Services.UserManagement.EmployeeAchievementService;
using HRMS_Domain.Models.DTOs.Approvals;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Approvals
{
    public class UserManagementApprovalServices : IUserManagementApprovals
    {
        private readonly IEmployeeAchievementService _employeeAchievementService;
        private readonly IEmployeeQualificationService _employeeQualificationService;
        private readonly IEmployeeBankInfoService _employeeBankInfoService;
        private readonly ICertificationCourseService _certificationCourseService;
        private readonly ICoreSkillsService _coreSkillsService;
        private readonly IEmployeeFamilyService _employeeFamilyService;
        private readonly ILanguageDataService _languageDataService;
        private readonly IMembershipService _membershipService;
        private readonly IEmployeeOtherCourseService _employeeOtherCourseService;
        private readonly IEmployeeReferenceService _referenceService;
        private readonly IPreviousEmploymentService _previousEmploymentService;
        private readonly IStatusRepository _statusRepository;
        public UserManagementApprovalServices(
            IEmployeeAchievementService employeeAchievementService,
            IEmployeeQualificationService employeeQualificationService,
            IEmployeeBankInfoService employeeBankInfoService,
            ICertificationCourseService certificationCourseService,
            ICoreSkillsService coreSkillsService,
            IEmployeeFamilyService employeeFamilyService,
            ILanguageDataService languageDataService,
            IMembershipService membershipService,
            IEmployeeOtherCourseService employeeOtherCourseService,
            IEmployeeReferenceService referenceService,
            IPreviousEmploymentService previousEmploymentService,
            IStatusRepository statusRepository)
        {
            _employeeAchievementService= employeeAchievementService;
            _employeeQualificationService = employeeQualificationService;
            _employeeBankInfoService = employeeBankInfoService;
            _certificationCourseService = certificationCourseService;
            _coreSkillsService = coreSkillsService; 
            _languageDataService = languageDataService;
            _employeeFamilyService = employeeFamilyService;
            _membershipService = membershipService;
            _employeeOtherCourseService = employeeOtherCourseService;
            _referenceService = referenceService;
            _previousEmploymentService = previousEmploymentService;
            _statusRepository = statusRepository;
        }
        public async Task<bool> UpdateChecklistStatusAsync(UpdateChecklistStatusRequest request, int UserId, CancellationToken ct = default)
        {
            Guard.Positive(request.ChecklistId, nameof(request.ChecklistId));
            Guard.Positive(request.RecordId, nameof(request.RecordId));
            Guard.Positive(request.StatusId, nameof(request.StatusId));

            // Validate status exists
            var statusExists = await _statusRepository.ExistsAsync(request.StatusId, ct);
            if (!statusExists)
                throw new ArgumentException($"Status with ID {request.StatusId} not found.", nameof(request.StatusId));

            switch (request.ChecklistId)
            {
                case 1: // Achievements
                    await _employeeAchievementService.UpdateEmployeeAchievement(request.RecordId, request.StatusId, UserId, ct);
                    return true;
                case 2: // Academy Qualification
                    await _employeeQualificationService.UpdateEmployeeQualificationStatus(request.RecordId, request.StatusId, UserId, ct);
                    return true;
                case 3: // Bank Information
                    await _employeeBankInfoService.UpdateEmployeeBankStatus(request.RecordId, request.StatusId, UserId, ct);
                    return true;
                case 4: // Certification Course
                    await _certificationCourseService.UpdateCertificationCourseStatus(request.RecordId, request.StatusId, UserId, ct);
                    return true;
                case 5: // Core Skills  
                    await _coreSkillsService.UpdateCoreSkillStatus(request.RecordId, request.StatusId, UserId, ct);
                    return true;
                case 6: // Family Info 
                    await _employeeFamilyService.UpdateEmployeeFamilyStatus(request.RecordId, request.StatusId, UserId, ct);
                    return true;
                case 7: // Membership
                    return await _languageDataService.UpdateLanguageDataStatus(request.RecordId, request.StatusId, UserId, ct);
                case 8: // Language Data
                    return await _membershipService.UpdateMembershipStatus(request.RecordId, request.StatusId, UserId, ct);
                case 9: // OtherCourses
                    await _employeeOtherCourseService.UpdateEmployeeOtherCourseStatus(request.RecordId, request.StatusId, UserId, ct);
                    return true;
                case 10: // References Checklist
                    await _referenceService.UpdateEmployeeReferenceStatus(request.RecordId, request.StatusId, UserId, ct);
                    return true;
                case 11: // Previous Employment
                    await _previousEmploymentService.UpdatePreviousEmploymentStatus(request.RecordId, request.StatusId, UserId, ct);
                    return true;
                default:
                    throw new NotSupportedException($"ChecklistId {request.ChecklistId} is not supported.");
            }
        }
        public async Task<List<PendingApprovalDto>> GetAllPendingApprovalsAsync(CancellationToken ct = default)
        {
            //var results = new List<PendingApprovalDto>();

            ////// 1. Achievements
            ////var achievements = await _employeeAchievementService.GetPendingApprovalsAsync(ct);
            ////results.AddRange(achievements);

            //// 2. Academy Qualification
            //var qualifications = await _employeeQualificationService.GetPendingEmployeeQualificationsAsync(ct);
            //results.AddRange(qualifications);

            //// 3. Bank Info
            //// 4. Certification Course
            //// 5. Core Skills
            //// 6. Family Info
            //// 7. Membership
            //var membership = await _membershipService.GetPendingMembershipsAsync(ct);
            //results.AddRange(membership);
            //// 8. Language Data
            //var language = await _languageDataService.GetPendingLanguageDataAsync(ct);
            //results.AddRange(language);
            //// 9. Other Courses
            //// 10. References
            //// 11. Previous Employment
            //var previousEmployment = await _previousEmploymentService.GetPendingPreviousEmploymentsAsync(ct);
            //results.AddRange(previousEmployment);

            //return results.OrderBy(r => r.CreatedDate).ToList();

            return await _statusRepository.GetAllPendingApprovalsAsync(ct);
        }

    }
}
