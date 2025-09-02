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
        public async Task<IEnumerable<UserDto>> GetUserListAsync(int? branchId = null, int? userId = null, string? userName = null, int? departmentId = null, int? teamId = null, int? reportingToId = null)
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

         //BranchId = u.BranchId,
         //BranchName = _hRMSDbContext.Branches
         //    .Where(b => b.BranchId == u.BranchId)
         //    .Select(b => b.BranchName)
         //    .FirstOrDefault(),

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

         //WeekScheduleId = u.WeekScheduleId,
         //WeekScheduleName = _hRMSDbContext.WeekSchedules
         //.Where(r => r.WeekScheduleId==u.WeekScheduleId)
         //.Select(r=>r.ScheduleName)
         //.FirstOrDefault(),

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

         AddedBy = u.AddedBy,
         AddedByName = _hRMSDbContext.Users
             .Where(a => a.UserId == u.AddedBy)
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
             .FirstOrDefault()
     })
     .ToListAsync();
            return userList;
        }

        public async Task<bool> CreateOrUpdateUserAsync(UserInDto dto)
        {
            var isUpdate = dto.UserId > 0;
            User user;
            string? oldUserSnapshot = null;


            if (isUpdate)
            {
                user = await _hRMSDbContext.Users.FindAsync(dto.UserId);
                if (user == null)
                    throw new KeyNotFoundException($"User with ID {dto.UserId} not found.");
                oldUserSnapshot = JsonSerializer.Serialize(user);
                user.EditedAt = DateTime.UtcNow;
                user.EditedBy = dto.EditedBy;
            }
            else
            {
                user = new User
                {
                    CreatedAt = DateTime.UtcNow,
                    AddedBy = dto.AddedBy
                };

                _hRMSDbContext.Users.Add(user);
            }

            // Common mapping
            user.UserName = dto.UserName;
            user.Email = dto.Email;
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

            await _hRMSDbContext.SaveChangesAsync();

            var oldUserJson = isUpdate ? JsonSerializer.Serialize(oldUserSnapshot) : null;
            var newUserJson = JsonSerializer.Serialize(user);
            var reason = new Reason
            {
                TableName = "Users",
                RecordId = user.UserId,
                OldValue = oldUserJson != null ? JsonDocument.Parse(oldUserJson) : null,
                NewValue = JsonDocument.Parse(newUserJson),
                ReasonText = isUpdate ? dto.ReasonToEdit : "Created new user",
                EditBy = dto.EditedBy ?? dto.AddedBy,
                EditedAt = DateTime.UtcNow
            };

            _hRMSDbContext.Reasons.Add(reason);
            await _hRMSDbContext.SaveChangesAsync();

            // Update ReasonId in User table
            user.ReasonId = reason.ReasonId;
            await _hRMSDbContext.SaveChangesAsync();
            return true;
        }
    }
}
