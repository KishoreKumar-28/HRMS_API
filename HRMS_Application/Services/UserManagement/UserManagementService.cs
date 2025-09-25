using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.EmployeeBank;
using HRMS_Domain.Models.DTOs.EmployeeReference;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Auth;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace HRMS_Application.Services.UserManagement
{
    public class UserManagementService : IUserManagementService
    {
        private readonly CurrentUserAccessor _currentUser;
        private readonly IUserManagement _userManagement;
        private readonly IAuditRepository _auditRepository;
        public UserManagementService(IUserManagement userManagement, IAuditRepository auditRepository, CurrentUserAccessor currentUser)
        {
            _userManagement = userManagement;
            _auditRepository = auditRepository;
            _currentUser = currentUser;
        }
        public static void ValidateUserInputDtoDetails(UserInDto dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto), "Invalid user data.");

            var invalidParams = new List<string>();
            if (dto.RoleId <= 0) invalidParams.Add(nameof(dto.RoleId));
            if (dto.BranchId <= 0) invalidParams.Add(nameof(dto.BranchId));
            if (dto.DepartmentId <= 0) invalidParams.Add(nameof(dto.DepartmentId));
            if (dto.TeamId <= 0) invalidParams.Add(nameof(dto.TeamId));
            //if (dto.WeekScheduleId <= 0) invalidParams.Add(nameof(dto.WeekScheduleId));
            if (dto.ShiftId <= 0) invalidParams.Add(nameof(dto.ShiftId));
            if (dto.DesignationId <= 0) invalidParams.Add(nameof(dto.DesignationId));
            if (dto.ReportingTo <= 0) invalidParams.Add(nameof(dto.ReportingTo));

            if (invalidParams.Any())
            {
                throw new ArgumentException(
                    $"{string.Join(", ", invalidParams)} must be greater than zero."
                );
            }
        }
        public async Task<IEnumerable<UserDto>> GetUserListAsync(Guid? companyId,
     int? branchId, int? userId, string? userName,
     int? departmentId, int? teamId, int? reportingToId,
     bool? isActive, CancellationToken ct)
        {
            Guard.ValidateIds(new Dictionary<string, int?>
            {
                { nameof(branchId), branchId },
                { nameof(userId), userId },
                { nameof(departmentId), departmentId },
                { nameof(teamId), teamId },
                { nameof(reportingToId), reportingToId }
            });

            var users = await _userManagement.GetUserListAsync(companyId, branchId, userId, userName,
                departmentId, teamId, reportingToId, isActive, ct);

            var reasonIds = users
       .Where(u => u.ReasonId.HasValue)
       .Select(u => u.ReasonId!.Value)
       .Distinct()
       .ToList();

            var reasons = reasonIds.Any()
        ? await _auditRepository.GetAuditLogs(reasonIds, ct)
        : new List<AuditLog>();

            var reasonDict = reasons
     .DistinctBy(r => r.AuditId)
     .ToDictionary(r => r.AuditId, r => r.AuditInfo);

            var result = users.Select(u => new UserDto
            {
                UserId = u.UserId,
                UserName = u.UserName,
                Email = u.Email,
                EmployeeCode = u.EmployeeCode,

                CompanyId = u.CompanyId,
                CompanyName = u.Company?.Name,

                RoleId = u.RoleId,
                RoleName = u.Role?.RoleName,

                BranchId = u.BranchId,
                BranchName = u.Branch?.BranchName,

                DepartmentId = u.DepartmentId,
                DepartmentName = u.Department?.DepartmentName,

                TeamId = u.TeamId,
                TeamName = u.Team?.TeamName,

                DesignationId = u.DesignationId,
                Designation = u.Designation?.DesignationName,

                ReportingTo = u.ReportingTo,
                ReportingToName = u.ReportingToNavigation?.UserName,

                WeekScheduleId = u.WeekScheduleId,
                WeekScheduleName = u.WeekSchedule?.ScheduleName,
                StartDay = u.WeekSchedule?.StartDay,
                EndDay = u.WeekSchedule?.EndDay,

                ShiftId = u.ShiftId,
                ShiftName = u.Shift?.ShiftName,
                StartTime = u.Shift?.StartTime,
                EndTime = u.Shift?.EndTime,

                CreatedBy = u.CreatedBy,
                CreatedByName = u.CreatedByNavigation?.UserName,

                EditedBy = u.EditedBy,
                EditedByName = u.EditedByNavigation?.UserName,

                CreatedAt = u.CreatedAt,
                EditedAt = u.EditedAt,

                ReasonId = u.ReasonId,
                ReasonName = u.ReasonId.HasValue && reasonDict.TryGetValue(u.ReasonId.Value, out var reasonName)
                        ? reasonName
                        : null,

                IsActive = u.IsActive,
                IsProbation = u.IsProbation,
                IsConfirmed = u.IsConfirmed,
                ConfirmedDate = u.ConfirmedDate,
                RelievedDate = u.RelievedDate,
                JoiningDate = u.JoiningDate,
                ProbationMonths = u.ProbationMonths,
                EmpTypeId = u.EmpTypeId,
                EmpTypeName = u.EmpType?.EmpTypeName
            });

            return result;
        }

        public async Task<bool> CreateUserAsync(UserInDto dto, CancellationToken ct)
        {
            ValidateUserInputDtoDetails(dto);
            dto.CreatedBy = _currentUser.UserIdInt();
            if (dto.CreatedBy == null || dto.CreatedBy <= 0)
                throw new ArgumentException("CreatedBy is required");

            var normalizedUserName = Guard.Normalize(dto.UserName);
            var normalizedEmail = Guard.Normalize(dto.Email)?.ToLowerInvariant();
            var normalizedEmployeeCode = Guard.Normalize(dto.EmployeeCode);

            if (await _userManagement.ExistsAsync(normalizedEmail, normalizedUserName, normalizedEmployeeCode, ct))
                throw new InvalidOperationException("User already exists.");

            if (string.IsNullOrWhiteSpace(normalizedUserName))
                throw new ArgumentException("UserName is required.", nameof(dto.UserName));
            if (string.IsNullOrWhiteSpace(normalizedEmail))
                throw new ArgumentException("Email is required.", nameof(dto.Email));
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                CreatedAt = DateTime.UtcNow,
                CreatedBy = dto.CreatedBy.Value,
                UserName = normalizedUserName!,
                Email = normalizedEmail!,
                Password = hashedPassword,
                EmployeeCode = normalizedEmployeeCode,
                CompanyId = dto.CompanyId,
                RoleId = dto.RoleId,
                BranchId = dto.BranchId,
                DepartmentId = dto.DepartmentId,
                TeamId = dto.TeamId,
                DesignationId = dto.DesignationId,
                ReportingTo = dto.ReportingTo,
                WeekScheduleId = dto.WeekScheduleId,
                ShiftId = dto.ShiftId,
                IsProbation = dto.IsProbation ?? false,
                ProbationMonths = dto.ProbationMonths,
                JoiningDate = dto.JoiningDate,
                IsActive = true,
                EmpTypeId = dto.EmpTypeId
            };

            var userId = await _userManagement.AddAsync(user, ct);
            var auditId = await _auditRepository.AddAsync(nameof(User), userId.ToString(), null, user, "Created new user", dto.CreatedBy.Value, ct);
            user.ReasonId = auditId;
            await _userManagement.UpdateAsync(user, ct);
            return true;
        }

        public async Task<bool> UpdateUserAsync(UserInDto dto, CancellationToken ct)
        {
            ValidateUserInputDtoDetails(dto);
            dto.EditedBy = _currentUser.UserIdInt();
            if (dto.EditedBy is null or <= 0)
                throw new ArgumentException("EditedBy is required.", nameof(dto.EditedBy));

            var user = await _userManagement.GetByIdAsync(dto.UserId, ct);
            if (user == null) throw new KeyNotFoundException($"User with ID {dto.UserId} not found.");

            var normalizedUserName = Guard.Normalize(dto.UserName);
            var normalizedEmail = Guard.Normalize(dto.Email)?.ToLowerInvariant();
            var normalizedEmployeeCode = Guard.Normalize(dto.EmployeeCode);

            if (await _userManagement.ExistsAsync(normalizedEmail, normalizedUserName, normalizedEmployeeCode, ct))
                throw new InvalidOperationException("User already exists.");

            if (string.IsNullOrWhiteSpace(normalizedUserName))
                throw new ArgumentException("UserName is required.", nameof(dto.UserName));
            if (string.IsNullOrWhiteSpace(normalizedEmail))
                throw new ArgumentException("Email is required.", nameof(dto.Email));

            var oldUserSnapshot = user;
            user.UserName = normalizedUserName;
            user.Email = normalizedEmail;
            user.EmployeeCode = normalizedEmployeeCode;
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }
            user.CompanyId = dto.CompanyId;
            user.RoleId = dto.RoleId;
            user.BranchId = dto.BranchId;
            user.DepartmentId = dto.DepartmentId;
            user.TeamId = dto.TeamId;
            user.DesignationId = dto.DesignationId;
            user.ReportingTo = dto.ReportingTo;
            user.WeekScheduleId = dto.WeekScheduleId;
            user.ShiftId = dto.ShiftId;
            user.IsActive = dto.IsActive;
            user.EmpTypeId = dto.EmpTypeId;
            user.EditedAt = DateTime.UtcNow;
            user.EditedBy = dto.EditedBy;
            user.IsProbation = dto.IsProbation ?? user.IsProbation;
            user.ProbationMonths = dto.ProbationMonths;
            user.IsConfirmed = dto.IsConfirmed ?? user.IsConfirmed;
            user.ConfirmedDate = dto.ConfirmedDate;

            user.EditedBy = dto.EditedBy;
            user.EditedAt = DateTime.UtcNow;

            await _userManagement.UpdateAsync(user, ct);

            var auditId = await _auditRepository.AddAsync(nameof(User), user.UserId.ToString(),
            oldUserSnapshot, user, dto.ReasonToEdit ?? "Updated user", dto.EditedBy.Value, ct);
            user.ReasonId = auditId;
            await _userManagement.UpdateAsync(user, ct);
            return true;
        }

        public async Task<bool> DeleteUserAsync(int userId, int deletedBy, string reasonText, CancellationToken ct)
        {
            if (deletedBy <= 0)
                throw new ArgumentException("DeletedBy is required.");
            var user = await _userManagement.GetByIdAsync(userId, ct);
            if (user == null) throw new KeyNotFoundException("User not found.");
            var oldUserSnapshot = user;
            user.IsActive = false;
            user.EditedBy = deletedBy;
            user.EditedAt = DateTime.UtcNow;

            await _userManagement.UpdateAsync(user, ct);

            var auditId = await _auditRepository.AddAsync(nameof(User), user.UserId.ToString(),
            oldUserSnapshot, user, reasonText ?? "Soft deleted user", deletedBy, ct);
            user.ReasonId = auditId;
            await _userManagement.UpdateAsync(user, ct);

            return true;
        }

        public async Task<PagedResult<UserDto>> GetUserListPagedAsync(
    string? searchText,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            var userslist = _userManagement.GetUserListQueryable(searchText,
        companyId: null,
        branchId: null,
        userId: null,
        userName: null,
        departmentId: null,
        teamId: null,
        reportingToId: null,
        isActive: null);

            var totalCount = await userslist.CountAsync(ct);


         //   var users = await userslist
         //.OrderBy(u => u.UserId) 
         //.Skip((pageNo - 1) * pageSize)
         //.Take(pageSize)
         //.ToListAsync(ct);

            List<User> users;
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {

                users = await userslist
                    .OrderBy(u => u.UserId)
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToListAsync(ct);
            }
            else
            {

                users = await userslist
                   .OrderBy(u => u.UserId)
                   .ToListAsync(ct);
            }


            var reasonIds = users.Where(u => u.ReasonId.HasValue)
                .Select(u => u.ReasonId!.Value)
                .Distinct()
                .ToList();

            var reasons = reasonIds.Any()
                ? await _auditRepository.GetAuditLogs(reasonIds, ct)
                : new List<AuditLog>();

            var reasonDict = reasons
                .DistinctBy(r => r.AuditId)
                .ToDictionary(r => r.AuditId, r => r.AuditInfo);


            var result = users.Select(u => new UserDto
            {
                UserId = u.UserId,
                UserName = u.UserName,
                Email = u.Email,
                EmployeeCode = u.EmployeeCode,
                CompanyId=u.CompanyId,
                CompanyName=u.Company?.Name,
                RoleId = u.RoleId,
                RoleName = u.Role?.RoleName,
                BranchId = u.BranchId,
                BranchName = u.Branch?.BranchName,
                DepartmentId = u.DepartmentId,
                DepartmentName = u.Department?.DepartmentName,
                TeamId = u.TeamId,
                TeamName = u.Team?.TeamName,
                ShiftId = u.ShiftId,
                ShiftName = u.Shift?.ShiftName,
                CreatedBy = u.CreatedBy,
                CreatedByName = u.CreatedByNavigation?.UserName,
                EditedBy = u.EditedBy,
                EditedByName = u.EditedByNavigation?.UserName,
                CreatedAt = u.CreatedAt,
                EditedAt = u.EditedAt,
                ReasonId = u.ReasonId,
                ReasonName = u.ReasonId.HasValue && reasonDict.TryGetValue(u.ReasonId.Value, out var reasonName) ? reasonName : null,
                IsActive = u.IsActive,
                EmpTypeId = u.EmpTypeId,
                EmpTypeName = u.EmpType?.EmpTypeName
            });

            return new PagedResult<UserDto>
            {
                Items = result,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }

        public async Task<IEnumerable<UserDto>> GetReportListAsync(
    Guid companyId,
    int? branchId,
    int? departmentId,
    CancellationToken ct)
        {
            if (companyId == Guid.Empty)
                throw new ArgumentException("CompanyId is required.", nameof(companyId));

            // fetch users with companyId + optional filters
            var users = await _userManagement.GetUserListAsync(
                companyId: companyId,
                branchId: branchId,
                userId: null,
                userName: null,
                departmentId: departmentId,
                teamId: null,
                reportingToId: null,
                isActive: null,
                ct: ct);


            users = users.Where(u =>
         !string.IsNullOrWhiteSpace(u.Role?.RoleName) &&
         !u.Role.RoleName.Contains("user", StringComparison.OrdinalIgnoreCase));

            var reasonIds = users
                .Where(u => u.ReasonId.HasValue)
                .Select(u => u.ReasonId!.Value)
                .Distinct()
                .ToList();

            var reasons = reasonIds.Any()
                ? await _auditRepository.GetAuditLogs(reasonIds, ct)
                : new List<AuditLog>();

            var reasonDict = reasons
                .DistinctBy(r => r.AuditId)
                .ToDictionary(r => r.AuditId, r => r.AuditInfo);

            // map to DTO
            var result = users.Select(u => new UserDto
            {
                UserId = u.UserId,
                UserName = u.UserName,
                Email = u.Email,
                EmployeeCode = u.EmployeeCode,
                CompanyId = u.CompanyId,
                CompanyName = u.Company?.Name,
                RoleId = u.RoleId,
                RoleName = u.Role?.RoleName,

                BranchId = u.BranchId,
                BranchName = u.Branch?.BranchName,

                DepartmentId = u.DepartmentId,
                DepartmentName = u.Department?.DepartmentName,

                TeamId = u.TeamId,
                TeamName = u.Team?.TeamName,

                DesignationId = u.DesignationId,
                Designation = u.Designation?.DesignationName,

                ReportingTo = u.ReportingTo,
                ReportingToName = u.ReportingToNavigation?.UserName,

                WeekScheduleId = u.WeekScheduleId,
                WeekScheduleName = u.WeekSchedule?.ScheduleName,
                StartDay = u.WeekSchedule?.StartDay,
                EndDay = u.WeekSchedule?.EndDay,

                ShiftId = u.ShiftId,
                ShiftName = u.Shift?.ShiftName,
                StartTime = u.Shift?.StartTime,
                EndTime = u.Shift?.EndTime,

                CreatedBy = u.CreatedBy,
                CreatedByName = u.CreatedByNavigation?.UserName,

                EditedBy = u.EditedBy,
                EditedByName = u.EditedByNavigation?.UserName,

                CreatedAt = u.CreatedAt,
                EditedAt = u.EditedAt,

                ReasonId = u.ReasonId,
                ReasonName = u.ReasonId.HasValue && reasonDict.TryGetValue(u.ReasonId.Value, out var reasonName)
                    ? reasonName
                    : null,

                IsActive = u.IsActive,
                IsProbation = u.IsProbation,
                IsConfirmed = u.IsConfirmed,
                ConfirmedDate = u.ConfirmedDate,
                RelievedDate = u.RelievedDate,
                JoiningDate = u.JoiningDate,
                ProbationMonths = u.ProbationMonths,
                EmpTypeId = u.EmpTypeId,
                EmpTypeName = u.EmpType?.EmpTypeName
            });

            return result;
        }


        public async Task<EmployeeProfileOthersDto> GetEmployeeProfileAsync(int userId, CancellationToken ct = default)
        {
            var (references, bankInfos) = await _userManagement.GetEmployeeProfileByUserAsync(userId, ct);

            var referenceDtos = references.Select(r => new EmployeeReferenceGetDto
            {
                ReferenceId = r.ReferenceId,
                ReferrerName = r.ReferrerName,
                CompanyCollegeName = r.CompanyCollegeName,
                Designation = r.Designation,
                Address = r.Address,
                PhoneNo = r.PhoneNo,
                StatusId = r.StatusId,
                StatusName = r.Status?.StatusAction,
                CreatedByName = r.CreatedByNavigation?.UserName,
                EditedByName = r.EditedByNavigation?.UserName,
                UserName = r.User?.UserName,
                IsActive = r.IsActive,
                CreatedAt = r.CreatedAt,
                EditedAt = r.EditedAt
            }).ToList();

            var bankInfoDtos = bankInfos.Select(b => new EmployeeBankInfoGetDto
            {
                BankInfoId = b.BankInfoId,
                UserId = b.UserId,
                EffectiveDate = b.EffectiveDate,
                PaymentTransaction = b.PaymentTransaction,
                Ifsccode = b.Ifsccode,
                BranchName = b.BranchName,
                BankAccountName = b.BankAccountName,
                BankAccountNo = b.BankAccountNo,
                AccountName = b.AccountName,
                AttachmentFilePath = b.AttachmentFilePath,
                AttachmentFilePathName = b.AttachmentFilePathName,
                StatusId = b.StatusId,
                StatusName = b.Status?.StatusAction,
                CreatedAt = b.CreatedAt,
                EditedAt = b.EditedAt,
                IsActive = b.IsActive,
                CreatedByUserName = b.CreatedByNavigation?.UserName,
                EditedByUserName = b.EditedByNavigation?.UserName
            }).ToList();

            return new EmployeeProfileOthersDto
            {
                References = referenceDtos,
                BankInfos = bankInfoDtos
            };
        }

    }
}
