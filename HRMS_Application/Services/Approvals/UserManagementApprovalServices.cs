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
        private readonly IEmployeeBankInfoService _employeeBankInfoService;
        private readonly ICertificationCourseService _certificationCourseService;
        private readonly ICoreSkillsService _coreSkillsService;
        private readonly ILanguageDataService _languageDataService;
        private readonly IMembershipService _membershipService;
        private readonly IEmployeeReferenceService _referenceService;
        private readonly IStatusRepository _statusRepository;
        public UserManagementApprovalServices(
            IEmployeeAchievementService employeeAchievementService,
            IEmployeeBankInfoService employeeBankInfoService,
            ICertificationCourseService certificationCourseService,
            ICoreSkillsService coreSkillsService,
            ILanguageDataService languageDataService,
            IMembershipService membershipService,
            IEmployeeReferenceService referenceService,
            IStatusRepository statusRepository)
        {
            _employeeAchievementService= employeeAchievementService;
            _employeeBankInfoService = employeeBankInfoService;
            _certificationCourseService = certificationCourseService;
            _coreSkillsService = coreSkillsService; 
            _languageDataService = languageDataService;
            _membershipService = membershipService;
            _referenceService = referenceService;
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
                case 3: // Bank Information
                    await _employeeBankInfoService.UpdateEmployeeBankStatus(request.RecordId, request.StatusId, UserId, ct);
                    return true;
                case 4: // Certification Course
                    await _certificationCourseService.UpdateCertificationCourseStatus(request.RecordId, request.StatusId, UserId, ct);
                    return true;
                case 5: // Core Skills  
                    await _coreSkillsService.UpdateCoreSkillStatus(request.RecordId, request.StatusId, UserId, ct);
                    return true;
                case 7: // Membership
                    return await _languageDataService.UpdateLanguageDataStatus(request.RecordId, request.StatusId, UserId, ct);

                case 8: // Language Data
                    return await _membershipService.UpdateMembershipStatus(request.RecordId, request.StatusId, UserId, ct);
                case 10: // References Checklist
                    await _referenceService.UpdateEmployeeReferenceStatus(request.RecordId, request.StatusId, UserId, ct);
                    return true;
                default:
                    throw new NotSupportedException($"ChecklistId {request.ChecklistId} is not supported.");
            }
        }
    }
}
