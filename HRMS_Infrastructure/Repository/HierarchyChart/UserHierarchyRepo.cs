using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.HierarchyChart;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.HierarchyChart;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.HierarchyChart
{
    public class UserHierarchyRepo:IUserHierarchy
    {
        private readonly HRMSDbContext _hRMSDbContext;
        public UserHierarchyRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }
        //public async Task<UserHierarchyDto?> GetUserHierarchyAsync(int userId)
        //{
        //    var user = await _hRMSDbContext.Users
        //        .FirstOrDefaultAsync(u => u.UserId == userId);

        //    if (user == null || user.ReportingTo == null)
        //        return null;

        //    // Get parent details
        //    var parent = await _hRMSDbContext.Users
        //        .Include(u => u.Department)
        //        .Include(u => u.Team)
        //        .Include(u => u.Designation)
        //        .FirstOrDefaultAsync(u => u.UserId == user.ReportingTo);

        //    if (parent == null)
        //        return null;

        //    var parentDto = new UserHierarchyDto
        //    {
        //        UserId = parent.UserId,
        //        UserName = parent.UserName,
        //        EmployeeCode = parent.EmployeeCode,
        //        DepartmentId = parent.DepartmentId,
        //        DepartmentName = parent.Department?.DepartmentName,
        //        TeamId = parent.TeamId,
        //        TeamName = parent.Team?.TeamName,
        //        DesignationId = parent.DesignationId,
        //        DesignationName = parent.Designation?.DesignationName
        //    };

        //    // Get all direct reports
        //    parentDto.DirectReports = await _hRMSDbContext.Users
        //        .Include(u => u.Department)
        //        .Include(u => u.Team)
        //        .Include(u => u.Designation)
        //        .Where(u => u.ReportingTo == parent.UserId)
        //        .Select(u => new UserHierarchyDto
        //        {
        //            UserId = u.UserId,
        //            UserName = u.UserName,
        //            EmployeeCode = u.EmployeeCode,
        //            DepartmentId = u.DepartmentId,
        //            DepartmentName = u.Department != null ? u.Department.DepartmentName : null,
        //            TeamId = u.TeamId,
        //            TeamName = u.Team != null ? u.Team.TeamName : null,
        //            DesignationId = u.DesignationId,
        //            DesignationName = u.Designation != null ? u.Designation.DesignationName : null
        //        })
        //        .ToListAsync();

        //    return parentDto;
        //}

        public async Task<User?> GetByIdAsync(int userId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.Users
                .Include(u => u.Department)
                .Include(u => u.Team)
                .Include(u => u.Designation)
                .FirstOrDefaultAsync(u => u.UserId == userId, ct);
        }

        public async Task<List<User>> GetDirectReportsAsync(int managerId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.Users
                .Include(u => u.Department)
                .Include(u => u.Team)
                .Include(u => u.Designation)
                .Where(u => u.ReportingTo == managerId)
                .ToListAsync(ct);
        }
    }
}
