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
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Approvals;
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
        private readonly IUserManagementApprovalRepository _userManagementApprovalRepository;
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
            IStatusRepository statusRepository,
            IUserManagementApprovalRepository userManagementApprovalRepository)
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
            _userManagementApprovalRepository= userManagementApprovalRepository;
        }
        public async Task UpdateChecklistStatusAsync(UpdateChecklistStatusRequest request, int UserId, CancellationToken ct = default)
        {
            Guard.Positive(request.ChecklistId, nameof(request.ChecklistId));
            Guard.Positive(request.StatusId, nameof(request.StatusId));
            if (!await _statusRepository.ExistsAsync(request.StatusId, ct))
                throw new ArgumentException($"Status with ID {request.StatusId} not found.", nameof(request.StatusId));
            
            foreach (int recordId in request.RecordIds)
            {
                Guard.Positive(recordId, nameof(recordId));

                switch (request.ChecklistId)
                {
                    case 1:
                        await _employeeAchievementService.UpdateEmployeeAchievement(recordId, request.StatusId, UserId, ct);
                        break;

                    case 2:
                        await _employeeQualificationService.UpdateEmployeeQualificationStatus(recordId, request.StatusId, UserId, ct);
                        break;

                    case 3:
                        await _employeeBankInfoService.UpdateEmployeeBankStatus(recordId, request.StatusId, UserId, ct);
                        break;

                    case 4:
                        await _certificationCourseService.UpdateCertificationCourseStatus(recordId, request.StatusId, UserId, ct);
                        break;

                    case 5:
                        await _coreSkillsService.UpdateCoreSkillStatus(recordId, request.StatusId, UserId, ct);
                        break;

                    case 6:
                        await _employeeFamilyService.UpdateEmployeeFamilyStatus(recordId, request.StatusId, UserId, ct);
                        break;

                    case 7:
                        await _languageDataService.UpdateLanguageDataStatus(recordId, request.StatusId, UserId, ct);
                        break;

                    case 8:
                        await _membershipService.UpdateMembershipStatus(recordId, request.StatusId, UserId, ct);
                        break;

                    case 9:
                        await _employeeOtherCourseService.UpdateEmployeeOtherCourseStatus(recordId, request.StatusId, UserId, ct);
                        break;

                    case 10:
                        await _referenceService.UpdateEmployeeReferenceStatus(recordId, request.StatusId, UserId, ct);
                        break;

                    case 11:
                        await _previousEmploymentService.UpdatePreviousEmploymentStatus(recordId, request.StatusId, UserId, ct);
                        break;

                    default:
                        throw new NotSupportedException($"ChecklistId {request.ChecklistId} is not supported.");
                }
            }

            AppLogger.Info($"Checklist {request.ChecklistId} updated for {request.RecordIds.Count()} record(s) by User={UserId} to Status={request.StatusId}");
        }
        public async Task<List<PendingApprovalDto>> GetAllPendingApprovalsAsync(
    Guid companyId,
    string? searchText = null,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            
            return await _userManagementApprovalRepository.GetAllPendingApprovalsAsync(companyId, searchText, pageNo, pageSize, ct);    
        }

    }
}
