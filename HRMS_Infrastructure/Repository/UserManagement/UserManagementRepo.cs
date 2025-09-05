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
        public async Task<IEnumerable<UserDto>> GetUserListAsync(int? branchId = null, int? userId = null, string? userName = null, int? departmentId = null, int? teamId = null, int? reportingToId = null, bool? IsActive = null, CancellationToken ct = default)
        {
            var query = _hRMSDbContext.Users.AsQueryable();

            if (branchId.HasValue)
                query = query.Where(u => u.BranchId == branchId);

            if (userId.HasValue)
                query = query.Where(u => u.UserId == userId);

            if (!string.IsNullOrWhiteSpace(userName))
                query = query.Where(u => u.UserName.Contains(userName));

            if (departmentId.HasValue)
                query = query.Where(u => u.DepartmentId == departmentId);

            if (teamId.HasValue)
                query = query.Where(u => u.TeamId == teamId);

            if (reportingToId.HasValue)
                query = query.Where(u => u.ReportingTo == reportingToId);
            
            if (IsActive.HasValue)
                query = query.Where(u => u.IsActive == IsActive);

            var userList = await query
     .Select(u => new UserDto
     {
         UserId = u.UserId,
         UserName = u.UserName,
         Email = u.Email,
         Password = u.Password,
         EmployeeCode = u.EmployeeCode,

         RoleId = u.RoleId,
         RoleName = _hRMSDbContext.Roles
             .Where(r => r.RoleId == u.RoleId)
             .Select(r => r.RoleName)
             .FirstOrDefault(),

         BranchId = u.BranchId,
         BranchName = _hRMSDbContext.Branches
             .Where(b => b.BranchId == u.BranchId)
             .Select(b => b.BranchName)
             .FirstOrDefault(),

         DepartmentId = u.DepartmentId,
         DepartmentName = _hRMSDbContext.Departments
             .Where(d => d.DepartmentId == u.DepartmentId)
             .Select(d => d.DepartmentName)
             .FirstOrDefault(),

         TeamId = u.TeamId,
         TeamName = _hRMSDbContext.Teams
             .Where(t => t.TeamId == u.TeamId)
             .Select(t => t.TeamName)
             .FirstOrDefault(),

         DesignationId = u.DesignationId,
         Designation = _hRMSDbContext.Designations
             .Where(d => d.DesignationId == u.DesignationId)
             .Select(d => d.DesignationName)
             .FirstOrDefault(),

         ReportingTo = u.ReportingTo,
         ReportingToName = _hRMSDbContext.Users
             .Where(r => r.UserId == u.ReportingTo)
             .Select(r => r.UserName)
             .FirstOrDefault(),

         WeekScheduleId = u.WeekScheduleId,
         WeekScheduleName = _hRMSDbContext.WeekSchedules
         .Where(r => r.WeekScheduleId==u.WeekScheduleId)
         .Select(r=>r.ScheduleName)
         .FirstOrDefault(),
          StartDay=_hRMSDbContext.WeekSchedules
           .Where(r => r.WeekScheduleId == u.WeekScheduleId)
         .Select(r => r.StartDay)
         .FirstOrDefault(),
         EndDay = _hRMSDbContext.WeekSchedules
           .Where(r => r.WeekScheduleId == u.WeekScheduleId)
         .Select(r => r.EndDay)
         .FirstOrDefault(),
         ShiftId = u.ShiftId,
         ShiftName = _hRMSDbContext.Shifts
             .Where(s => s.ShiftId == u.ShiftId)
             .Select(s => s.ShiftName)
             .FirstOrDefault(),
         StartTime = _hRMSDbContext.Shifts
             .Where(s => s.ShiftId == u.ShiftId)
             .Select(s => s.StartTime)
             .FirstOrDefault(),
         EndTime = _hRMSDbContext.Shifts
             .Where(s => s.ShiftId == u.ShiftId)
             .Select(s => s.EndTime)
             .FirstOrDefault(),

         IsActive = u.IsActive,

         CreatedBy = u.CreatedBy,
         CreatedByName = _hRMSDbContext.Users
             .Where(a => a.UserId == u.CreatedBy)
             .Select(a => a.UserName)
             .FirstOrDefault(),

         EditedBy = u.EditedBy,
         EditedByName = _hRMSDbContext.Users
             .Where(e => e.UserId == u.EditedBy)
             .Select(e => e.UserName)
             .FirstOrDefault(),

         CreatedAt = u.CreatedAt,
         EditedAt = u.EditedAt,

         ReasonId = u.ReasonId,
         ReasonName = _hRMSDbContext.Reasons
             .Where(r => r.ReasonId == u.ReasonId)
             .Select(r => r.ReasonText)
             .FirstOrDefault(),
          IsProbation=u.IsProbation,
          IsConfirmed=u.IsConfirmed,
          ConfirmedDate=u.ConfirmedDate,
          RelievedDate=u.RelievedDate,
          JoiningDate=u.JoiningDate,
          ProbationMonths=u.ProbationMonths
     })
     .ToListAsync(ct);
            return userList;
        }

        public async Task<bool> CreateUserAsync(UserInDto dto, CancellationToken ct = default)
        {
            if (dto.CreatedBy == null || dto.CreatedBy <= 0)
                throw new ArgumentException("CreatedBy is required.");
            if(await _hRMSDbContext.Users.AnyAsync(u => u.Email == dto.Email, ct))
        throw new InvalidOperationException("A user with this email already exists.");
            var user = new User
            {
                CreatedAt = DateTime.UtcNow,
                CreatedBy = dto.CreatedBy,
                UserName = dto.UserName,
                Email = dto.Email,
                Password = dto.Password,
                EmployeeCode = dto.EmployeeCode,
                RoleId = dto.RoleId,
                BranchId = dto.BranchId,
                DepartmentId = dto.DepartmentId,
                TeamId = dto.TeamId,
                DesignationId = dto.DesignationId,
                ReportingTo = dto.ReportingTo,
                WeekScheduleId = dto.WeekScheduleId,
                ShiftId = dto.ShiftId,
                IsProbation=(bool)dto.IsProbation,
                ProbationMonths=dto.ProbationMonths,
                JoiningDate=dto.JoiningDate,
                IsActive = dto.IsActive
            };
            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            _hRMSDbContext.Users.Add(user);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new Reason
            {
                TableName = "Users",
                RecordId = user.UserId,
                OldValue = null,
                NewValue = JsonSerializer.Serialize(user),
                ReasonText = "Created new user",
                EditBy = dto.CreatedBy,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.Reasons.Add(reason);
            await _hRMSDbContext.SaveChangesAsync(ct);

            user.ReasonId = reason.ReasonId;
            await _hRMSDbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return true;
        }
        public async Task<bool> UpdateUserAsync(UserInDto dto, CancellationToken ct = default)
        {
            if (dto.EditedBy == null || dto.EditedBy <= 0)
                throw new ArgumentException("EditedBy is required.");

            var user = await _hRMSDbContext.Users.FindAsync(dto.UserId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {dto.UserId} not found.");

            var oldUserSnapshot = JsonSerializer.Serialize(user);

            // Update fields
           // user.UserName = dto.UserName;
            //user.Email = dto.Email;
            user.Password = dto.Password;
            user.EmployeeCode = dto.EmployeeCode;
            user.RoleId = dto.RoleId;
            user.BranchId = dto.BranchId;
            user.DepartmentId = dto.DepartmentId;
            user.TeamId = dto.TeamId;
            user.DesignationId = dto.DesignationId;
            user.ReportingTo = dto.ReportingTo;
            user.WeekScheduleId = dto.WeekScheduleId;
            user.ShiftId = dto.ShiftId;
            user.IsActive = dto.IsActive;
            user.EditedAt = DateTime.UtcNow;
            user.EditedBy = dto.EditedBy;
            user.IsProbation = (bool)dto.IsProbation;
            user.ProbationMonths = dto.ProbationMonths;
            user.IsConfirmed = (bool)dto.IsConfirmed;
            user.ConfirmedDate = dto.ConfirmedDate;

            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new Reason
            {
                TableName = "Users",
                RecordId = user.UserId,
                OldValue = oldUserSnapshot,
                NewValue = JsonSerializer.Serialize(user),
                ReasonText = dto.ReasonToEdit ?? "Updated user",
                EditBy = dto.EditedBy,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.Reasons.Add(reason);
            await _hRMSDbContext.SaveChangesAsync(ct);

            user.ReasonId = reason.ReasonId;
            await _hRMSDbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return true;
        }
        public async Task<bool> DeleteUserAsync(int userId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var user = await _hRMSDbContext.Users.FindAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found.");

            var oldUserSnapshot = JsonSerializer.Serialize(user);

            user.IsActive = false;
            user.EditedAt = DateTime.UtcNow;
            user.EditedBy = deletedBy;
            user.RelievedDate = DateOnly.FromDateTime(DateTime.UtcNow);
            using var transaction = await _hRMSDbContext.Database.BeginTransactionAsync(ct);
            await _hRMSDbContext.SaveChangesAsync(ct);

            var reason = new Reason
            {
                TableName = "Users",
                RecordId = user.UserId,
                OldValue = oldUserSnapshot,
                NewValue = JsonSerializer.Serialize(user),
                ReasonText = reasonText ?? "Soft deleted user",
                EditBy = deletedBy,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.Reasons.Add(reason);
            await _hRMSDbContext.SaveChangesAsync(ct);

            user.ReasonId = reason.ReasonId;
            await _hRMSDbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return true;
        }

    }
}
