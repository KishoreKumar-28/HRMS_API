using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class UserManagementRepo:IUserManagement
    {
        private readonly HRMSDbContext _hRMSDbContext;
         public UserManagementRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;

        }
        //    public async Task<IEnumerable<UserDto>> GetUserListAsync(
        //int? branchId = null,
        //int? userId = null,
        //string? userName = null,
        //int? departmentId = null,
        //int? teamId = null,
        //int? reportingToId = null,
        //bool? isActive = null,
        //CancellationToken ct = default)
        //    {
        //        var query = _hRMSDbContext.Users
        //            .Include(u => u.Role)
        //            .Include(u => u.Branch)
        //            .Include(u => u.Department)
        //            .Include(u => u.Team)
        //            .Include(u => u.Designation)
        //            .Include(u => u.ReportingToNavigation)   // assuming navigation property
        //            .Include(u => u.WeekSchedule)
        //            .Include(u => u.Shift)
        //            .Include(u => u.CreatedByNavigation)     // assuming navigation property
        //            .Include(u => u.EditedByNavigation)      // assuming navigation property

        //            .AsQueryable();

        //        // Filters
        //        if (branchId.HasValue)
        //            query = query.Where(u => u.BranchId == branchId);

        //        if (userId.HasValue)
        //            query = query.Where(u => u.UserId == userId);

        //        if (!string.IsNullOrWhiteSpace(userName))
        //            query = query.Where(u => u.UserName.Contains(userName));

        //        if (departmentId.HasValue)
        //            query = query.Where(u => u.DepartmentId == departmentId);

        //        if (teamId.HasValue)
        //            query = query.Where(u => u.TeamId == teamId);

        //        if (reportingToId.HasValue)
        //            query = query.Where(u => u.ReportingTo == reportingToId);

        //        if (isActive.HasValue)
        //            query = query.Where(u => u.IsActive == isActive);

        //        var userList = await query.Select(u => new UserDto
        //        {
        //            UserId = u.UserId,
        //            UserName = u.UserName,
        //            Email = u.Email,
        //            Password = u.Password,
        //            EmployeeCode = u.EmployeeCode,

        //            RoleId = u.RoleId,
        //            RoleName = u.Role.RoleName,

        //            BranchId = u.BranchId,
        //            BranchName = u.Branch.BranchName,

        //            DepartmentId = u.DepartmentId,
        //            DepartmentName = u.Department.DepartmentName,

        //            TeamId = u.TeamId,
        //            TeamName = u.Team.TeamName,

        //            DesignationId = u.DesignationId,
        //            Designation = u.Designation.DesignationName,

        //            ReportingTo = u.ReportingTo,
        //            ReportingToName = u.ReportingToNavigation.UserName,

        //            WeekScheduleId = u.WeekScheduleId,
        //            WeekScheduleName = u.WeekSchedule.ScheduleName,
        //            StartDay = u.WeekSchedule.StartDay,
        //            EndDay = u.WeekSchedule.EndDay,

        //            ShiftId = u.ShiftId,
        //            ShiftName = u.Shift.ShiftName,
        //            StartTime = u.Shift.StartTime,
        //            EndTime = u.Shift.EndTime,

        //            IsActive = u.IsActive,

        //            CreatedBy = u.CreatedBy,
        //            CreatedByName = u.CreatedByNavigation.UserName,

        //            EditedBy = u.EditedBy,
        //            EditedByName = u.EditedByNavigation.UserName,

        //            CreatedAt = u.CreatedAt,
        //            EditedAt = u.EditedAt,

        //            ReasonId = u.ReasonId,          
        //            ReasonName = _hRMSDbContext.AuditLogs
        //         .Where(r => r.AuditId == u.ReasonId)
        //         .Select(r => r.AuditInfo)
        //         .FirstOrDefault(),
        //            IsProbation = u.IsProbation,
        //            IsConfirmed = u.IsConfirmed,
        //            ConfirmedDate = u.ConfirmedDate,
        //            RelievedDate = u.RelievedDate,
        //            JoiningDate = u.JoiningDate,
        //            ProbationMonths = u.ProbationMonths
        //        }).ToListAsync(ct);

        //        return userList;
        //    }



        //    public async Task<bool> CreateUserAsync(UserInDto dto, CancellationToken ct = default)
        //    {
        //        if (dto.CreatedBy is null or <= 0)
        //            throw new ArgumentException("CreatedBy is required.", nameof(dto.CreatedBy));

        //        var normalizedUserName = Normalize(dto.UserName);
        //        var normalizedEmail = Normalize(dto.Email)?.ToLowerInvariant();
        //        var normalizedEmployeeCode = Normalize(dto.EmployeeCode);

        //        if (string.IsNullOrWhiteSpace(normalizedUserName))
        //            throw new ArgumentException("UserName is required.", nameof(dto.UserName));
        //        if (string.IsNullOrWhiteSpace(normalizedEmail))
        //            throw new ArgumentException("Email is required.", nameof(dto.Email));

        //        // Duplicate check in one query
        //        var existingUser = await _hRMSDbContext.Users
        //            .Where(u => u.UserName == normalizedUserName
        //                     || u.Email == normalizedEmail
        //                     || (normalizedEmployeeCode != null && u.EmployeeCode == normalizedEmployeeCode))
        //            .Select(u => new { u.UserName, u.Email, u.EmployeeCode })
        //            .FirstOrDefaultAsync(ct);

        //        if (existingUser != null)
        //        {
        //            if (existingUser.UserName == normalizedUserName)
        //                throw new InvalidOperationException($"A user with username '{normalizedUserName}' already exists.");
        //            if (existingUser.Email == normalizedEmail)
        //                throw new InvalidOperationException($"A user with email '{normalizedEmail}' already exists.");
        //            if (existingUser.EmployeeCode == normalizedEmployeeCode)
        //                throw new InvalidOperationException($"A user with employee code '{normalizedEmployeeCode}' already exists.");
        //        }


        //        await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);



        //            var user = new User
        //            {
        //                CreatedAt = DateTime.UtcNow,
        //                CreatedBy = dto.CreatedBy.Value,
        //                UserName = normalizedUserName!,
        //                Email = normalizedEmail!,
        //                Password = dto.Password,
        //                EmployeeCode = normalizedEmployeeCode,
        //                RoleId = dto.RoleId,
        //                BranchId = dto.BranchId,
        //                DepartmentId = dto.DepartmentId,
        //                TeamId = dto.TeamId,
        //                DesignationId = dto.DesignationId,
        //                ReportingTo = dto.ReportingTo,
        //                WeekScheduleId = dto.WeekScheduleId,
        //                ShiftId = dto.ShiftId,
        //                IsProbation = dto.IsProbation ?? false,
        //                ProbationMonths = dto.ProbationMonths,
        //                JoiningDate = dto.JoiningDate,
        //                IsActive = dto.IsActive
        //            };

        //            _hRMSDbContext.Users.Add(user);
        //            await _hRMSDbContext.SaveChangesAsync(ct); // UserId generated

        //            // Step 2: Create Reason with UserId
        //            var reason = new AuditLog
        //            {
        //                TableName = nameof(User),
        //                RecordId = user.UserId,
        //                OldValue = null,
        //                NewValue = JsonSerializer.Serialize(user, new JsonSerializerOptions { IgnoreNullValues = true }),
        //                AuditInfo = "Created new user",
        //                EditBy = dto.CreatedBy.Value,
        //                EditedAt = DateTime.UtcNow
        //            };

        //            _hRMSDbContext.AuditLogs.Add(reason);
        //            await _hRMSDbContext.SaveChangesAsync(ct); // ReasonId generated

        //            // Step 3: Update User with ReasonId
        //            user.ReasonId = reason.AuditId;
        //            await _hRMSDbContext.SaveChangesAsync(ct);

        //            // Commit everything in one transaction
        //            await transaction.CommitAsync(ct);

        //            return true;

        //    }

        //    private static string? Normalize(string? value) =>
        //        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        //    public async Task<bool> UpdateUserAsync(UserInDto dto, CancellationToken ct = default)
        //    {
        //        if (dto.EditedBy is null or <= 0)
        //            throw new ArgumentException("EditedBy is required.", nameof(dto.EditedBy));

        //        var user = await _hRMSDbContext.Users.FindAsync(new object[] { dto.UserId }, ct);
        //        if (user == null)
        //            throw new KeyNotFoundException($"User with ID {dto.UserId} not found.");

        //        // Snapshot before update
        //        var oldUserSnapshot = JsonSerializer.Serialize(new
        //        {
        //            user.UserName,
        //            user.Email,
        //            user.EmployeeCode,
        //            user.RoleId,
        //            user.BranchId,
        //            user.DepartmentId,
        //            user.TeamId,
        //            user.DesignationId,
        //            user.ReportingTo,
        //            user.WeekScheduleId,
        //            user.ShiftId,
        //            user.IsProbation,
        //            user.ProbationMonths,
        //            user.IsConfirmed,
        //            user.ConfirmedDate,
        //            user.IsActive
        //        });

        //        // Normalize inputs
        //        var normalizedUserName = dto.UserName?.Trim();
        //        var normalizedEmail = dto.Email?.Trim().ToLowerInvariant();
        //        var normalizedEmployeeCode = dto.EmployeeCode?.Trim();

        //        // Duplicate checks (only if changed)
        //        if (!string.IsNullOrWhiteSpace(normalizedUserName) && user.UserName != normalizedUserName &&
        //            await _hRMSDbContext.Users.AnyAsync(u => u.UserName == normalizedUserName && u.UserId != dto.UserId, ct))
        //            throw new InvalidOperationException($"Username '{normalizedUserName}' is already in use.");

        //        if (!string.IsNullOrWhiteSpace(normalizedEmail) && user.Email != normalizedEmail &&
        //            await _hRMSDbContext.Users.AnyAsync(u => u.Email == normalizedEmail && u.UserId != dto.UserId, ct))
        //            throw new InvalidOperationException($"Email '{normalizedEmail}' is already in use.");

        //        if (!string.IsNullOrEmpty(normalizedEmployeeCode) && user.EmployeeCode != normalizedEmployeeCode &&
        //            await _hRMSDbContext.Users.AnyAsync(u => u.EmployeeCode == normalizedEmployeeCode && u.UserId != dto.UserId, ct))
        //            throw new InvalidOperationException($"Employee code '{normalizedEmployeeCode}' is already in use.");

        //        // Begin transaction
        //        await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);

        //            // Update fields
        //            user.UserName = normalizedUserName ?? user.UserName;
        //            user.Email = normalizedEmail ?? user.Email;
        //            user.EmployeeCode = normalizedEmployeeCode ?? user.EmployeeCode;
        //            user.Password = dto.Password;
        //            user.RoleId = dto.RoleId;
        //            user.BranchId = dto.BranchId;
        //            user.DepartmentId = dto.DepartmentId;
        //            user.TeamId = dto.TeamId;
        //            user.DesignationId = dto.DesignationId;
        //            user.ReportingTo = dto.ReportingTo;
        //            user.WeekScheduleId = dto.WeekScheduleId;
        //            user.ShiftId = dto.ShiftId;
        //            user.IsActive = dto.IsActive;
        //            user.EditedAt = DateTime.UtcNow;
        //            user.EditedBy = dto.EditedBy;
        //            user.IsProbation = dto.IsProbation ?? user.IsProbation;
        //            user.ProbationMonths = dto.ProbationMonths;
        //            user.IsConfirmed = dto.IsConfirmed ?? user.IsConfirmed;
        //            user.ConfirmedDate = dto.ConfirmedDate;

        //            // Reason log
        //            var reason = new AuditLog
        //            {
        //                TableName = nameof(User),
        //                RecordId = user.UserId,
        //                OldValue = oldUserSnapshot,
        //                NewValue = JsonSerializer.Serialize(new
        //                {
        //                    user.UserName,
        //                    user.Email,
        //                    user.EmployeeCode,
        //                    user.RoleId,
        //                    user.BranchId,
        //                    user.DepartmentId,
        //                    user.TeamId,
        //                    user.DesignationId,
        //                    user.ReportingTo,
        //                    user.WeekScheduleId,
        //                    user.ShiftId,
        //                    user.IsProbation,
        //                    user.ProbationMonths,
        //                    user.IsConfirmed,
        //                    user.ConfirmedDate,
        //                    user.IsActive
        //                }),
        //                AuditInfo = dto.ReasonToEdit ?? "Updated user",
        //                EditBy = dto.EditedBy,
        //                EditedAt = DateTime.UtcNow
        //            };

        //            _hRMSDbContext.AuditLogs.Add(reason);

        //            // Save both user + reason in one go
        //            await _hRMSDbContext.SaveChangesAsync(ct);

        //            // Link reason back to user
        //            user.ReasonId = reason.AuditId;

        //            await _hRMSDbContext.SaveChangesAsync(ct);

        //            // Commit transaction
        //            await transaction.CommitAsync(ct);

        //            return true;

        //    }


        //    public async Task<bool> DeleteUserAsync(int userId, int deletedBy, string reasonText, CancellationToken ct = default)
        //    {
        //        var user = await _hRMSDbContext.Users.FindAsync(new object[] { userId }, ct);
        //        if (user == null)
        //            throw new KeyNotFoundException($"User with ID {userId} not found.");

        //        // Snapshot before deletion
        //        var oldUserSnapshot = JsonSerializer.Serialize(new
        //        {
        //            user.UserId,
        //            user.UserName,
        //            user.Email,
        //            user.EmployeeCode,
        //            user.IsActive,
        //            user.RelievedDate
        //        });

        //        // Mark as inactive (soft delete)
        //        user.IsActive = false;
        //        user.EditedAt = DateTime.UtcNow;
        //        user.EditedBy = deletedBy;
        //        user.RelievedDate = DateOnly.FromDateTime(DateTime.UtcNow);

        //        await using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);


        //            // Reason log
        //            var reason = new AuditLog
        //            {
        //                TableName = nameof(User),
        //                RecordId = user.UserId,
        //                OldValue = oldUserSnapshot,
        //                NewValue = JsonSerializer.Serialize(new
        //                {
        //                    user.UserId,
        //                    user.UserName,
        //                    user.Email,
        //                    user.EmployeeCode,
        //                    user.IsActive,
        //                    user.RelievedDate
        //                }),
        //                AuditInfo = string.IsNullOrWhiteSpace(reasonText) ? "Soft deleted user" : reasonText,
        //                EditBy = deletedBy,
        //                EditedAt = DateTime.UtcNow
        //            };

        //            _hRMSDbContext.AuditLogs.Add(reason);

        //            // Save both User + Reason in one go
        //            await _hRMSDbContext.SaveChangesAsync(ct);

        //            // Now update User with generated ReasonId
        //            user.ReasonId = reason.AuditId;
        //            await _hRMSDbContext.SaveChangesAsync(ct);

        //            await transaction.CommitAsync(ct);
        //            return true;

        //    }

        public async Task<IEnumerable<User>> GetUsersAsync(Guid? companyId=null,
 int? branchId = null,
 int? userId = null,
 string? userName = null,
 int? departmentId = null,
 int? teamId = null,
 int? reportingToId = null,
 bool? isActive = null,
 CancellationToken ct = default)
        {
            var query = _hRMSDbContext.Users.AsQueryable();
            if (companyId.HasValue) query = query.Where(u => u.CompanyId == companyId);
            if (branchId.HasValue) query = query.Where(u => u.BranchId == branchId);
            if (userId.HasValue) query = query.Where(u => u.UserId == userId);
            if (!string.IsNullOrWhiteSpace(userName)) query = query.Where(u => u.UserName.Contains(userName));
            if (departmentId.HasValue) query = query.Where(u => u.DepartmentId == departmentId);
            if (teamId.HasValue) query = query.Where(u => u.TeamId == teamId);
            if (reportingToId.HasValue) query = query.Where(u => u.ReportingTo == reportingToId);
            if (isActive.HasValue) query = query.Where(u => u.IsActive == isActive);

            return await query
                //.Include(u => u.Company)
                .Include(u => u.Role)
                //.Include(u => u.Branch)
                .Include(u => u.Department)
                .Include(u => u.Team)
                .Include(u => u.Designation)
                .Include(u => u.ReportingToNavigation)
                .Include(u => u.WeekSchedule)
                .Include(u => u.Shift)
                .Include(u => u.CreatedByNavigation)
                .Include(u => u.EditedByNavigation)
                //.Include(u => u.ReasonId) 
                .ToListAsync(ct);
        }


        public async Task<User?> GetByIdAsync(int userId, CancellationToken ct)
        {
            return await _hRMSDbContext.Users.FindAsync(new object[] { userId }, ct);
        }

        public async Task<bool> ExistsAsync(string email, string userName, string? employeeCode, CancellationToken ct)
        {
            return await _hRMSDbContext.Users.AnyAsync(u =>
                u.Email == email || u.UserName == userName ||
                (!string.IsNullOrEmpty(employeeCode) && u.EmployeeCode == employeeCode), ct);
        }

        public async Task<int> AddAsync(User entity, CancellationToken ct)
        {
            _hRMSDbContext.Users.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
            return entity.UserId;
        }

        public async Task UpdateAsync(User entity, CancellationToken ct)
        {
            _hRMSDbContext.Users.Update(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }

    }
}
