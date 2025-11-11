using HRMS_Application.Interfaces.Approvals;
using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserManagement.CertificationCourse;
using HRMS_Application.Interfaces.UserManagement.CoreSkillsService;
using HRMS_Application.Interfaces.UserManagement.EmployeeAchievementService;
using HRMS_Application.Interfaces.UserManagement.EmployeeBankInfoService;
using HRMS_Application.Interfaces.UserManagement.EmployeeReferenceService;
using HRMS_Application.Services.UserManagement;
using HRMS_Application.Services.UserManagement.EmployeeAchievementService;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Approvals;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Approvals;
using HRMS_Infrastructure.Interfaces.StatusRepo;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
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
        private readonly IMembership _membership;
        private readonly ILanguageData _languageData;
        private readonly IUserManagement _userManagement;
        private readonly CurrentUserAccessor _currentUser;
        private readonly INotificationService _notificationService;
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
            IUserManagementApprovalRepository userManagementApprovalRepository,
            IMembership membership,
            IUserManagement userManagement,
            CurrentUserAccessor currentUser,
            INotificationService notificationService,
            ILanguageData languageData
            )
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
            _membership= membership;
            _userManagement = userManagement;
            _currentUser = currentUser;
            _notificationService = notificationService;
            _languageData = languageData;
        }
        public async Task UpdateChecklistStatusAsync(UpdateChecklistStatusRequest request, int UserId, CancellationToken ct = default)
        {            
            foreach (var record in request.RecordIds)
            {
                Guard.Positive(record.ChecklistId, nameof(record.ChecklistId));
                Guard.Positive(request.StatusId, nameof(request.StatusId));
                if (!await _statusRepository.ExistsAsync(request.StatusId, ct))
                    throw new ArgumentException($"Status with ID {request.StatusId} not found.", nameof(request.StatusId));

                Guard.Positive(record.RecordId, nameof(record.RecordId));

                switch (record.ChecklistId)
                {
                    case 1:
                        await _employeeAchievementService.UpdateEmployeeAchievement(record.RecordId, request.StatusId, UserId, ct);
                        break;

                    case 2:
                        await _employeeQualificationService.UpdateEmployeeQualificationStatus(record.RecordId, request.StatusId, UserId, ct);
                        break;

                    case 3:
                        await _employeeBankInfoService.UpdateEmployeeBankStatus(record.RecordId, request.StatusId, UserId, ct);
                        break;

                    case 4:
                        await _certificationCourseService.UpdateCertificationCourseStatus(record.RecordId, request.StatusId, UserId, ct);
                        break;

                    case 5:
                        await _coreSkillsService.UpdateCoreSkillStatus(record.RecordId, request.StatusId, UserId, ct);
                        break;

                    case 6:
                        await _employeeFamilyService.UpdateEmployeeFamilyStatus(record.RecordId, request.StatusId, UserId, ct);
                        break;

                    case 7:
                        await UpdateLanguageStatusInternal(record.RecordId, request.StatusId, UserId, ct);
                        break;

                    case 8:
                        await UpdateMembershipStatusInternal(record.RecordId, request.StatusId, UserId, ct);
                        break;

                    case 9:
                        await _employeeOtherCourseService.UpdateEmployeeOtherCourseStatus(record.RecordId, request.StatusId, UserId, ct);
                        break;

                    case 10:
                        await _referenceService.UpdateEmployeeReferenceStatus(record.RecordId, request.StatusId, UserId, ct);
                        break;

                    case 11:
                        await _previousEmploymentService.UpdatePreviousEmploymentStatus(record.RecordId, request.StatusId, UserId, ct);
                        break;

                    default:
                        throw new NotSupportedException($"ChecklistId {record.ChecklistId} is not supported.");
                }
            }

            AppLogger.Info($"Checklist updated for {request.RecordIds.Count()} record(s) by User={UserId} to Status={request.StatusId}");
        }

        private async Task UpdateMembershipStatusInternal(int membershipId, int statusId, int userId, CancellationToken ct = default)
        {
            var entity = await _membership.GetByIdAsync(membershipId, ct)
                       ?? throw new KeyNotFoundException($"Membership {membershipId} not found.");
            if (entity.UserId == null)
                throw new InvalidOperationException("Membership record is not associated with any user.");
            var user = await _userManagement.GetByIdAsync((int)entity.UserId, ct)
                       ?? throw new KeyNotFoundException($"User {entity.UserId} not found.");
            if(user==null)
                throw new KeyNotFoundException($"User with ID {entity.UserId} does not exist.");
            
            await _membershipService.UpdateMembershipStatus(membershipId, statusId, userId, ct);

            var config = await _currentUser.GetByCompanyModuleAsync(
               user.CompanyId,
               user.BranchId,
               ModuleConstants.UserManagement,
               ModuleConstants.HRMembership,
               ct
               );
            
            if(config==null)
                return;

            string notifTitle = config?.Title ?? "You received membership status change notification";
            string notifMessage = config?.Description
                ?? $"You have received the membership notification";
            string notifAction = config?.Action ?? NotificationActions.HOME_WHATS_NEW;

            await _notificationService.SendNotificationAsync(
                (int)entity.UserId,
                notifTitle,
                notifMessage,
                notifAction,
                entity.MembershipId.ToString(),
                ct);

        }

        private async Task UpdateLanguageStatusInternal(int langId, int statusId, int userId, CancellationToken ct = default)
        {
            var entity = await _languageData.GetByIdAsync(langId, ct)
                       ?? throw new KeyNotFoundException($"Language {langId} not found.");
            if (entity.UserId<=0)
                throw new InvalidOperationException("Language record is not associated with any user.");
            var user = await _userManagement.GetByIdAsync((int)entity.UserId, ct)
                       ?? throw new KeyNotFoundException($"User {entity.UserId} not found.");
            if (user == null)
                throw new KeyNotFoundException($"User with ID {entity.UserId} does not exist.");

            await _languageDataService.UpdateLanguageDataStatus(langId, statusId, userId, ct);

            var config = await _currentUser.GetByCompanyModuleAsync(
               user.CompanyId,
               user.BranchId,
               ModuleConstants.UserManagement,
               ModuleConstants.HRLanguageSkills,
               ct
               );

            if (config == null)
                return;

            string notifTitle = config?.Title ?? "You received language skill status change notification";
            string notifMessage = config?.Description
                ?? $"You have received the language skill notification from the HR.";
            string notifAction = config?.Action ?? NotificationActions.HOME_WHATS_NEW;

            await _notificationService.SendNotificationAsync(
                (int)entity.UserId,
                notifTitle,
                notifMessage,
                notifAction,
                entity.LanguageDataId.ToString(),
                ct);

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
