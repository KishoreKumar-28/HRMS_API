using HRMS_Application.Interfaces.HierarchyChart;
using HRMS_Domain.Models.DTOs.HierarchyChart;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.HierarchyChart;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.HierarchyChart
{
    public class UserHierarchyService : IUserHierarchyService
    {
        private readonly IUserHierarchy _userHierarchyRepo;

        public UserHierarchyService(IUserHierarchy userHierarchyRepo)
        {
            _userHierarchyRepo = userHierarchyRepo;
        }

        public async Task<UserHierarchyDto?> GetUserHierarchyAsync(int userId, CancellationToken ct = default)
        {
            // Get the user
            var user = await _userHierarchyRepo.GetByIdAsync(userId, ct);
            if (user == null || user.ReportingTo == null)
                return null;

            // Get parent (ReportingTo)
            var parent = await _userHierarchyRepo.GetByIdAsync(user.ReportingTo.Value, ct);
            if (parent == null) return null;

            var parentDto = MapToDto(parent);

            // Fetch direct reports under parent
            var reports = await _userHierarchyRepo.GetDirectReportsAsync(parent.UserId, ct);
            parentDto.DirectReports = reports.Select(MapToDto).ToList();

            return parentDto;
        }

        private static UserHierarchyDto MapToDto(User user)
        {
            return new UserHierarchyDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                EmployeeCode = user.EmployeeCode,
                DepartmentId = user.DepartmentId,
                DepartmentName = user.Department?.DepartmentName,
                TeamId = user.TeamId,
                TeamName = user.Team?.TeamName,
                DesignationId = user.DesignationId,
                DesignationName = user.Designation?.DesignationName
            };
        }
    }
}
