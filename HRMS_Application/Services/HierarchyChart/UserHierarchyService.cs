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

        //public async Task<UserHierarchyDto?> GetUserHierarchyAsync(int userId, CancellationToken ct = default)
        //{
        //    // Get the user
        //    var user = await _userHierarchyRepo.GetByIdAsync(userId, ct);
        //    if (user == null || user.ReportingTo == null)
        //        return null;

        //    // Get parent (ReportingTo)
        //    var parent = await _userHierarchyRepo.GetByIdAsync(user.ReportingTo.Value, ct);
        //    if (parent == null) return null;

        //    var parentDto = MapToDto(parent);

        //    // Fetch direct reports under parent
        //    var reports = await _userHierarchyRepo.GetDirectReportsAsync(parent.UserId, ct);
        //    parentDto.DirectReports = reports.Select(MapToDto).ToList();

        //    return parentDto;
        //}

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

            // Fetch siblings (direct reports under the parent)
            var siblings = await _userHierarchyRepo.GetDirectReportsAsync(parent.UserId, ct);
            parentDto.DirectReports = siblings.Select(MapToDto).ToList();

            // Find the current user in the sibling list
            var currentUserDto = parentDto.DirectReports.FirstOrDefault(r => r.UserId == user.UserId);
            if (currentUserDto != null)
            {
                // Fetch direct reports of the current user (down layer)
                var downReports = await _userHierarchyRepo.GetDirectReportsAsync(user.UserId, ct);
                currentUserDto.DirectReports = downReports.Select(MapToDto).ToList();
            }

            return parentDto;
        }
        public async Task<UserHierarchyDto?> GetHierarchyAsync(int userId, CancellationToken ct = default)
        {
            // Get the user
            var user = await _userHierarchyRepo.GetByIdAsync(userId, ct);
            if (user == null)
                return null;

            // Map current user
            var userDto = MapToDto(user);

            // Fetch direct reports (reporting-to list)
            var directReports = await _userHierarchyRepo.GetDirectReportsAsync(user.UserId, ct);
            userDto.DirectReports = directReports.Select(MapToDto).ToList();

            // Optionally: fetch one more level down for each direct report
            foreach (var report in userDto.DirectReports)
            {
                var downReports = await _userHierarchyRepo.GetDirectReportsAsync(report.UserId, ct);
                report.DirectReports = downReports.Select(MapToDto).ToList();
            }

            return userDto;
        }

        public async Task<ManagerTeamResponseDto?> GetManagerAndTeamsAsync(int userId, CancellationToken ct = default)
        {
            var user = await _userHierarchyRepo.GetByIdAsync(userId, ct);
            if (user == null) return null;

            // If the user has a manager, build the tree starting from manager
            if (user.ReportingTo.HasValue)
            {
                var manager = await _userHierarchyRepo.GetByIdAsync(user.ReportingTo.Value, ct);
                if (manager != null)
                {
                    return await BuildUserTreeAsync(manager, ct);
                }
            }

            // If no manager → build from user
            return await BuildUserTreeAsync(user, ct);
        }

        private async Task<ManagerTeamResponseDto> BuildUserTreeAsync(User user, CancellationToken ct)
        {
            var dto = new ManagerTeamResponseDto
            {
                User = MapToDto(user),
                Teams = new List<TeamWiseUserDto>()
            };

            var reports = await _userHierarchyRepo.GetDirectReportsAsync(user.UserId, ct);

            if (reports.Any())
            {
                var teamList = new List<TeamWiseUserDto>();

                foreach (var group in reports.GroupBy(r => new { r.TeamId, r.Team?.TeamName }))
                {
                    var teamUsers = new List<ManagerTeamResponseDto>();

                    // 👇 Sequential recursion (one by one, avoids DbContext threading issue)
                    foreach (var report in group)
                    {
                        var childDto = await BuildUserTreeAsync(report, ct);
                        teamUsers.Add(childDto);
                    }

                    teamList.Add(new TeamWiseUserDto
                    {
                        TeamId = group.Key.TeamId ?? 0,
                        TeamName = group.Key.TeamName ?? "Unknown",
                        Users = teamUsers
                    });
                }

                dto.Teams = teamList;
            }

            return dto;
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
        public async Task<List<UserCardDto>> GetAllUsersAsync(int? departmentId = null, CancellationToken ct = default)
        {
            return await _userHierarchyRepo.GetAllUsersAsync(departmentId, ct);
        }
    }
}
