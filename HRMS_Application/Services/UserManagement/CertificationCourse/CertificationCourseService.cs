using HRMS_Application.Interfaces.Notifications;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Application.Interfaces.UserManagement.CertificationCourse;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.UserManagement.CertificationCourse;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement.CertificationCourse
{
    public class CertificationCourseService : ICertificationCourseService
    {
        private readonly ICertificationCourseRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly CurrentUserAccessor _user;
        private readonly INotificationService _notificationService;
        private readonly IUserManagementService _userRepo;               

        public CertificationCourseService(ICertificationCourseRepository repository, IAuditRepository audit, CurrentUserAccessor currentUserAccessor, INotificationService notificationService, IUserManagementService userManagementService)
        {
            _repo = repository;
            _audit = audit;
            _user = currentUserAccessor;
            _notificationService = notificationService;
            _userRepo = userManagementService;            
        }

        public async Task AddCertificationCourse(CertificationCourseDto dto, int userId, CancellationToken cancellationToken = default)
        {

            if (!dto.IsCertification)
            {
                await _repo.SoftDeleteUserCourses(dto.UserId, cancellationToken);
                var emptyCourse = new HRMS_Domain.Models.Entity.CertificationCourse
                {
                    IsCertification = dto.IsCertification,
                    CertificationCourseName = null,
                    InstituteName = null,
                    ValidUpto = null,
                    YearOfPassing = null,
                    CourseAppraisal = null,                    
                    CreatedBy = userId,
                    UserId = dto.UserId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                var newVal = JsonSerializer.Serialize(new
                {
                    emptyCourse.CourseId,
                    emptyCourse.StatusId,
                    emptyCourse.EditedBy,
                    emptyCourse.EditedAt
                });

                var audit = await _audit.AddAsync(
                    TableConstants.CertificationCourse,
                    emptyCourse.CourseId.ToString(),
                    null,
                    newVal,
                    "No Certification declared by user",
                    userId
                );

                emptyCourse.ReasonId = audit;

                await _repo.AddCertificationCourse(emptyCourse, userId, cancellationToken);
                return;
            }
            
            if (string.IsNullOrWhiteSpace(dto.CertificationCourseName))
                throw new ArgumentException("Certification course name cannot be empty or whitespace.");
            if (string.IsNullOrWhiteSpace(dto.InstituteName))
                throw new ArgumentException("Institute name cannot be empty or whitespace.");
            if (string.IsNullOrWhiteSpace(dto.ValidUpto))
                throw new ArgumentException("Valid Upto cannot be empty or whitespace.");
            if (string.IsNullOrWhiteSpace(dto.YearOfPassing))
                throw new ArgumentException("Year of Passing cannot be empty or whitespace.");
            if (string.IsNullOrWhiteSpace(dto.CourseAppraisal))
                throw new ArgumentException("Course Appraisal cannot be empty or whitespace.");

            bool exists = await _repo.CertificationCourseExistsAsync(dto.UserId, dto.CertificationCourseName, cancellationToken);
            if (exists)
                throw new InvalidOperationException($"The certification course '{dto.CertificationCourseName}' already exists for this user.");


            var course = new HRMS_Domain.Models.Entity.CertificationCourse
            {
                IsCertification = dto.IsCertification,
                CertificationCourseName = dto.CertificationCourseName,               
                InstituteName = dto.InstituteName,
                ValidUpto = dto.ValidUpto,
                YearOfPassing = dto.YearOfPassing,
                CourseAppraisal = dto.CourseAppraisal,                
                CreatedBy = userId,
                UserId = dto.UserId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };


            var newValue = JsonSerializer.Serialize(new
            {
                course.CourseId,
                course.StatusId,
                course.EditedBy,
                course.EditedAt
            });

            var auditId = await _audit.AddAsync(TableConstants.CertificationCourse, course.CourseId.ToString(), null, newValue, "New Certification Course Added", userId);

            course.ReasonId = auditId;

            await _repo.AddCertificationCourse(course, userId, cancellationToken);

            var createdByUser = await _userRepo.GetUserByIdAsync(userId, cancellationToken)
                ?? throw new KeyNotFoundException("Created by user not found.");

            var companyId = createdByUser.CompanyId;

            var config = await _user.GetByCompanyModuleAsync(
                companyId,
                null,
                ModuleConstants.UserManagement,
                ModuleConstants.CertificationCourse,
                cancellationToken
                );

            string notifTitle = config?.Title ?? "New Certification Course Submitted";
            string notifMessage = config?.Description
                ?? $"{createdByUser.UserName} has submitted a new certification course '{dto.CertificationCourseName}' for approval.";
            string notifAction = config?.Action ?? NotificationActions.WORKFORCE_PENDING_APPROVALS;

            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, cancellationToken);

            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    hrUserIds,
                    notifTitle,
                    notifMessage,
                    notifAction,
                    course.CourseId.ToString(),
                    cancellationToken
                );

                AppLogger.Info($"[AddCertificationCourse] Notification sent to HR users for course '{dto.CertificationCourseName}'.");
            }

            else
            {
                AppLogger.Warn("[AddCertificationCourse] No HR users found for notification.");
            }

            AppLogger.Info($"[AddCertificationCourse] Certification course added successfully. CourseId={course.CourseId}");

        }

        public async Task UpdateCertificationCourse(CertificationCourseDto dto, int userId, CancellationToken cancellationToken = default)
        {
            if (!dto.IsCertification)
            {
                await _repo.SoftDeleteUserCourses(dto.UserId, cancellationToken);
                var emptyCourse = new HRMS_Domain.Models.Entity.CertificationCourse
                {
                    IsCertification = dto.IsCertification,
                    CertificationCourseName = null,
                    InstituteName = null,
                    ValidUpto = null,
                    YearOfPassing = null,
                    CourseAppraisal = null,                    
                    CreatedBy = userId,
                    UserId = dto.UserId,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                var newVal = JsonSerializer.Serialize(new
                {
                    emptyCourse.CourseId,
                    emptyCourse.StatusId,
                    emptyCourse.EditedBy,
                    emptyCourse.EditedAt
                });

                var audit = await _audit.AddAsync(
                    TableConstants.CertificationCourse,
                    emptyCourse.CourseId.ToString(),
                    null,
                    newVal,
                    "No Certification declared by user",
                    userId
                );

                emptyCourse.ReasonId = audit;

                await _repo.AddCertificationCourse(emptyCourse, userId, cancellationToken);
                return;
            }

            if (dto.CourseId == null || dto.CourseId <= 0)
                throw new ArgumentException("Course ID is required for update.");


            var course = await _repo.GetCertificationCourseById(dto.CourseId.Value);
            if (course == null)
                throw new KeyNotFoundException($"Certification course with ID {dto.CourseId} not found.");


            var oldValue = JsonSerializer.Serialize(new
            {
                course.CourseId,
                course.StatusId,
                course.EditedBy,
                course.EditedAt
            });

            course.IsCertification = dto.IsCertification;

            if (string.IsNullOrWhiteSpace(dto.CertificationCourseName))
            {               
                    throw new InvalidOperationException($"The certification course not to empty.");                
            }
            course.CertificationCourseName = dto.CertificationCourseName;


            if (!string.IsNullOrWhiteSpace(dto.InstituteName))
                course.InstituteName = dto.InstituteName;

            if (!string.IsNullOrWhiteSpace(dto.ValidUpto))
                course.ValidUpto = dto.ValidUpto;

            if (!string.IsNullOrWhiteSpace(dto.YearOfPassing))
                course.YearOfPassing = dto.YearOfPassing;

            if (!string.IsNullOrWhiteSpace(dto.CourseAppraisal))
                course.CourseAppraisal = dto.CourseAppraisal;

            course.EditedBy = userId;
            course.UserId = dto.UserId;
            course.EditedAt = DateTime.UtcNow;



            var newValue = JsonSerializer.Serialize(new
            {
                course.CourseId,
                course.StatusId,
                course.EditedBy,
                course.EditedAt
            });

            var auditlog = await _audit.AddAsync(TableConstants.CertificationCourse, course.CourseId.ToString(), oldValue, newValue, dto.ReasonToEdit ?? "Certification Course Updated", userId);
            course.ReasonId = auditlog;

            await _repo.UpdateCertificationCourse(course, userId, cancellationToken);

            var updatedByUser = await _userRepo.GetUserByIdAsync(userId, cancellationToken)
                ?? throw new KeyNotFoundException("Updated by user not found.");

            var companyId = updatedByUser.CompanyId;

            var config = await _user.GetByCompanyModuleAsync(
                companyId,
                null,
                ModuleConstants.UserManagement,
                ModuleConstants.CertificationCourse,
                cancellationToken
            );

            string notifTitle = config?.Title ?? "Certification Course Updated";
            string notifMessage = config?.Description
                ?? $"{updatedByUser.UserName} has updated the certification course '{dto.CertificationCourseName}'.";
            string notifAction = config?.Action ?? NotificationActions.WORKFORCE_PENDING_APPROVALS;

            var hrUserIds = await _user.GetHrUserIdsAsync(companyId, cancellationToken);
            
            if (hrUserIds != null && hrUserIds.Any())
            {
                await _notificationService.SendNotificationsAsync(
                    hrUserIds,
                    notifTitle,
                    notifMessage,
                    notifAction,
                    course.CourseId.ToString(),
                    cancellationToken
                );

                AppLogger.Info($"[UpdateCertificationCourse] Notification sent to HR users for course '{dto.CertificationCourseName}'.");
            }
            else
            {
                AppLogger.Warn("[UpdateCertificationCourse] No HR users found for notification.");
            }

            AppLogger.Info($"[UpdateCertificationCourse] Certification course updated successfully. CourseId={course.CourseId}");
        }
    
        public async Task DeleteCertificationCourse(int courseId, int userId, string reasonText, CancellationToken cancellationToken = default)
        {
            if(courseId == 0)
            {
                throw new ArgumentNullException(nameof(courseId));
            }

            var course = await _repo.GetCertificationCourseById(courseId);

            if (course == null)
            {
                throw new KeyNotFoundException("Certification course not found.");
            }
           
            var oldValue = JsonSerializer.Serialize(course);
             
            course.IsActive = false;
            course.EditedBy = userId;           
            course.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(course);

            var auditlog = await _audit.AddAsync(TableConstants.CertificationCourse, course.CourseId.ToString(), oldValue, newValue, string.IsNullOrWhiteSpace(reasonText) ? "Soft deleted passport data" : reasonText, userId);

            await _repo.DeleteCertificationCourse(course, userId, cancellationToken);
        }


        // HR use
        public async Task UpdateCertificationCourseStatus(int courseId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            if(courseId <= 0)
            {
                throw new ArgumentException("Invalid course ID.", nameof(courseId));
            }
            if(statusId <= 0)
                throw new ArgumentException("Invalid status ID.", nameof(statusId));

            var course = await _repo.GetCertificationCourseById(courseId);

            if (course == null)
                throw new KeyNotFoundException("Certification course not found.");

            var newStatus = await _repo.GetStatusById(statusId, cancellationToken)
                ?? throw new ArgumentException($"Status ID '{statusId}' not found in the database.");

            var pendingStatus = await _repo.GetStatusByAction("Pending", cancellationToken);
            var approvedStatus = await _repo.GetStatusByAction("Approved", cancellationToken);
            var rejectedStatus = await _repo.GetStatusByAction("Rejected", cancellationToken);

            if (pendingStatus == null || approvedStatus == null || rejectedStatus == null)
            {
                throw new Exception("Required statuses (Pending/Approved/Rejected) are not properly configured in the database.");
            }

            if (course.StatusId == pendingStatus.StatusId &&
               (newStatus.StatusId == approvedStatus.StatusId || newStatus.StatusId == rejectedStatus.StatusId))
            {
                
            }
            else if (course.StatusId == rejectedStatus.StatusId && newStatus.StatusId == approvedStatus.StatusId)
            {
                            
            }
            else if (course.StatusId == newStatus.StatusId)
            {
                throw new InvalidOperationException("The course is already in the requested status.");
            }
            else
            {
                throw new InvalidOperationException(
                    $"Invalid status transition from {course.StatusId} to {newStatus.StatusId}.");
            }

            var oldValue = JsonSerializer.Serialize(new
            {
                course.CourseId,
                course.StatusId,
                course.EditedBy,
                course.EditedAt
            });

            course.StatusId = newStatus.StatusId;
            course.EditedBy = userId;
            course.EditedAt = DateTime.UtcNow;

            var newValue = JsonSerializer.Serialize(new
            {
                course.CourseId,
                course.StatusId,
                course.EditedBy,
                course.EditedAt
            });

            var auditLog = await _audit.AddAsync(TableConstants.CertificationCourse, course.CourseId.ToString(), oldValue, newValue, $"{newStatus.StatusAction} Certification Course", userId);

            await _repo.UpdateCertificationCourseStatus(courseId, statusId, userId, cancellationToken);

            var courseOwner = await _userRepo.GetUserByIdAsync(course.UserId, cancellationToken)
                ?? throw new KeyNotFoundException("Course owner not found.");

            var updatedBy = await _userRepo.GetUserByIdAsync(userId, cancellationToken)
                ?? throw new KeyNotFoundException("Updated user not found.");

            var companyId = updatedBy.CompanyId;

            var config = await _user.GetByCompanyModuleAsync(
                companyId,
                null,
                ModuleConstants.UserManagement,
                ModuleConstants.CertificationCourseHrApprove,
                cancellationToken
                );

            
            
            string notifTitle = config?.Title ?? $"Certification Course {newStatus.StatusAction}";
            string notifMessage = config?.Description
                ?? $"Your certification course (ID: {course.CourseId}) has been {newStatus.StatusAction.ToLower()} by {updatedBy.UserName}.";
            string notifAction = config?.Action ?? NotificationActions.MY_PROFILE_VIEW;

            await _notificationService.SendNotificationAsync(
                courseOwner.UserId,
                notifTitle,
                notifMessage,
                notifAction,
                course.CourseId.ToString(),
                cancellationToken
                );

            AppLogger.Info($"[UpdateCertificationCourseStatus] Notification sent to {courseOwner.UserName} (UserId={courseOwner.UserId})");
        }

        // HR and user use               
        public async Task<PagedResult<CertificationCourseGetDto>> GetCertificationCoursesAsync(
        int userId,
        int? courseId = null,
        int? targetUserId = null,
        string? searchText = null,
        int? pageNo = 1,
        int? pageSize = 10,
        Guid? companyId = null,
        short? branchId = null,
        CancellationToken cancellationToken = default)
        {
            var (courses, totalCount) = await _repo.GetCertificationCoursesAsync(
                userId, courseId, targetUserId, searchText, pageNo, pageSize, companyId, branchId, cancellationToken);

            var filteredCourses = courses
                .Where(c =>
                c.IsCertification == true &&
                (!string.IsNullOrWhiteSpace(c.CertificationCourseName) ||
                !string.IsNullOrWhiteSpace(c.InstituteName) ||
                !string.IsNullOrWhiteSpace(c.CourseAppraisal)))
                .ToList();

            var result = filteredCourses.Select(c => new CertificationCourseGetDto
            {
                CourseId = c.CourseId,
                CertificationCourseName = c.CertificationCourseName,
                IsCertification = c.IsCertification,
                Institute = c.Institute,
                InstituteName = c.InstituteName,
                ValidUpto = c.ValidUpto,
                YearOfPassing = c.YearOfPassing,
                CourseAppraisal = c.CourseAppraisal,
                StatusId = c.StatusId,
                StatusName = c.Status.StatusAction,
                CreatedAt = c.CreatedAt,
                EditedAt = c.EditedAt,
                IsActive = c.IsActive,
                CreatedByName = c.CreatedByNavigation?.UserName,
                EditedByName = c.EditedByNavigation?.UserName,
                UserName = c.User?.UserName
            });

            return new PagedResult<CertificationCourseGetDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }


    }
}
