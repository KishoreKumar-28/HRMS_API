using HRMS_Application.Interfaces.HierarchyChart;
using HRMS_Domain.Models.DTOs.HierarchyChart;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.HierarchyChart;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
        public async Task<PagedResult<UserHierarchyDto>> GetHierarchyAsync(
     int userId,
     string? searchText = null,
     int? pageNo = null,
     int? pageSize = null,
     CancellationToken ct = default)
        {
            // Get the main user
            var user = await _userHierarchyRepo.GetByIdAsync(userId, ct);
            if (user == null)
                return new PagedResult<UserHierarchyDto>
                {
                    Items = Enumerable.Empty<UserHierarchyDto>(),
                    TotalCount = 0,
                    PageNo = pageNo ?? 0,
                    PageSize = pageSize ?? 0
                };

            // Map current user
            var userDto = MapToDto(user);

            // Get direct reports
            var directReports = await _userHierarchyRepo.GetDirectReportsAsync(user.UserId, ct);

            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                directReports = directReports.Where(dr =>
                    (!string.IsNullOrEmpty(dr.UserName) && dr.UserName.Contains(searchText, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(dr.Email) && dr.Email.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }

            // Convert to DTOs
            var directReportDtos = directReports.Select(MapToDto).ToList();

            // Fetch one more level down for each direct report
            foreach (var report in directReportDtos)
            {
                var downReports = await _userHierarchyRepo.GetDirectReportsAsync(report.UserId, ct);
                report.DirectReports = downReports.Select(MapToDto).ToList();
            }

            int totalCount = directReportDtos.Count;

            // Apply pagination if provided
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                directReportDtos = directReportDtos
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToList();
            }

            // Attach paginated results
            userDto.DirectReports = directReportDtos;

            // Return paginated hierarchy
            return new PagedResult<UserHierarchyDto>
            {
                Items = new List<UserHierarchyDto> { userDto },
                TotalCount = totalCount,
                PageNo = pageNo ?? 0,
                PageSize = pageSize ?? 0
            };
        }

        //   public async Task<PagedResult<UserHierarchyDto>> GetHierarchyAllAsync(
        //int userId,
        //Guid companyId,
        //int branchId,
        //string? searchText = null,
        //int? pageNo = null,
        //int? pageSize = null,
        //CancellationToken ct = default)
        //   {
        //       // Get the main user
        //       var user = await _userHierarchyRepo.GetByIdAsync(userId, ct);
        //       if (user == null)
        //           return new PagedResult<UserHierarchyDto>
        //           {
        //               Items = Enumerable.Empty<UserHierarchyDto>(),
        //               TotalCount = 0,
        //               PageNo = pageNo ?? 0,
        //               PageSize = pageSize ?? 0
        //           };

        //       // Map current user
        //       var userDto = MapToDto(user);

        //       // Get direct reports
        //       var directReports = await _userHierarchyRepo.GetDirectReportsAllAsync(companyId, branchId, ct);

        //       // Apply search filter if provided
        //       if (!string.IsNullOrWhiteSpace(searchText))
        //       {
        //           directReports = directReports.Where(dr =>
        //               (!string.IsNullOrEmpty(dr.UserName) && dr.UserName.Contains(searchText, StringComparison.OrdinalIgnoreCase)) ||
        //               (!string.IsNullOrEmpty(dr.Email) && dr.Email.Contains(searchText, StringComparison.OrdinalIgnoreCase))
        //           ).ToList();
        //       }

        //       // Convert to DTOs
        //       var directReportDtos = directReports.Select(MapToDto).ToList();

        //       // Fetch one more level down for each direct report
        //       foreach (var report in directReportDtos)
        //       {
        //           var downReports = await _userHierarchyRepo.GetDirectReportsAsync(report.UserId, ct);
        //           report.DirectReports = downReports.Select(MapToDto).ToList();
        //       }

        //       int totalCount = directReportDtos.Count;

        //       // Apply pagination if provided
        //       if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
        //       {
        //           directReportDtos = directReportDtos
        //               .Skip((pageNo.Value - 1) * pageSize.Value)
        //               .Take(pageSize.Value)
        //               .ToList();
        //       }

        //       // Attach paginated results
        //       userDto.DirectReports = directReportDtos;

        //       // Return paginated hierarchy
        //       return new PagedResult<UserHierarchyDto>
        //       {
        //           Items = new List<UserHierarchyDto> { userDto },
        //           TotalCount = totalCount,
        //           PageNo = pageNo ?? 0,
        //           PageSize = pageSize ?? 0
        //       };
        //   }

        public async Task<PagedResult<UserHierarchyDto>> GetHierarchyAllAsync(
    int userId,
    Guid companyId,
    int branchId,
    string? searchText = null,
    int? pageNo = null,
    int? pageSize = null,
    CancellationToken ct = default)
        {
            // Get the main user
            var user = await _userHierarchyRepo.GetByIdAsync(userId, ct);
            if (user == null)
                return new PagedResult<UserHierarchyDto>
                {
                    Items = Enumerable.Empty<UserHierarchyDto>(),
                    TotalCount = 0,
                    PageNo = pageNo ?? 0,
                    PageSize = pageSize ?? 0
                };

            // Map current user
            var userDto = MapToDto(user);

            // HashSet to track seen EmployeeCode values and avoid duplicates
            var seenEmployeeCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Add root user's code (if any) to the seen set so root won't be duplicated in children
            if (!string.IsNullOrWhiteSpace(userDto.EmployeeCode))
                seenEmployeeCodes.Add(userDto.EmployeeCode);

            // Get direct reports (raw list)
            var directReports = await _userHierarchyRepo.GetDirectReportsAllAsync(companyId, branchId, ct);

            // Apply search filter if provided
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                directReports = directReports.Where(dr =>
                    (!string.IsNullOrEmpty(dr.UserName) && dr.UserName.Contains(searchText, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(dr.Email) && dr.Email.Contains(searchText, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }

            // Build unique direct report DTOs (skip any whose EmployeeCode is already seen)
            var directReportDtos = new List<UserHierarchyDto>();
            foreach (var dr in directReports)
            {
                var code = dr.EmployeeCode ?? string.Empty;
                if (string.IsNullOrWhiteSpace(code))
                {
                    // If you want to dedupe also when EmployeeCode is empty, handle accordingly.
                    // Here we allow entries with empty code (they won't collide).
                }

                // Only include if not seen yet
                if (!string.IsNullOrWhiteSpace(code))
                {
                    if (!seenEmployeeCodes.Add(code))
                    {
                        // already seen - skip this duplicate
                        continue;
                    }
                }

                var dto = MapToDto(dr);
                directReportDtos.Add(dto);
            }

            // Fetch one more level down for each direct report, skipping already-seen EmployeeCodes
            foreach (var report in directReportDtos)
            {
                var downReports = await _userHierarchyRepo.GetDirectReportsAsync(report.UserId, ct);

                var childDtos = new List<UserHierarchyDto>();
                foreach (var child in downReports)
                {
                    var childCode = child.EmployeeCode ?? string.Empty;

                    // If child has an employee code and it's already seen, skip it
                    if (!string.IsNullOrWhiteSpace(childCode))
                    {
                        if (!seenEmployeeCodes.Add(childCode))
                            continue; // duplicate, skip
                    }

                    childDtos.Add(MapToDto(child));
                }

                report.DirectReports = childDtos;
            }

            // totalCount = number of unique direct report nodes returned (change if you want it to include children)
            int totalCount = directReportDtos.Count;

            // Apply pagination if provided (pagination on direct reports list)
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                directReportDtos = directReportDtos
                    .Skip((pageNo.Value - 1) * pageSize.Value)
                    .Take(pageSize.Value)
                    .ToList();
            }

            // Attach paginated results
            userDto.DirectReports = directReportDtos;

            // Return paginated hierarchy
            return new PagedResult<UserHierarchyDto>
            {
                Items = new List<UserHierarchyDto> { userDto },
                TotalCount = totalCount,
                PageNo = pageNo ?? 0,
                PageSize = pageSize ?? 0
            };
        }


        //public async Task<ManagerTeamResponseDto?> GetManagerAndTeamsAsync(int userId, CancellationToken ct = default)
        //{
        //    var user = await _userHierarchyRepo.GetByIdAsync(userId, ct);
        //    if (user == null) return null;

        //    // If the user has a manager, build the tree starting from manager
        //    if (user.ReportingTo.HasValue)
        //    {
        //        var manager = await _userHierarchyRepo.GetByIdAsync(user.ReportingTo.Value, ct);
        //        if (manager != null)
        //        {
        //            return await BuildUserTreeAsync(manager, ct);
        //        }
        //    }

        //    // If no manager → build from user
        //    return await BuildUserTreeAsync(user, ct);
        //}

        //private async Task<ManagerTeamResponseDto> BuildUserTreeAsync(User user, CancellationToken ct)
        //{
        //    var dto = new ManagerTeamResponseDto
        //    {
        //        User = MapToDto(user),
        //        Teams = new List<TeamWiseUserDto>()
        //    };

        //    var reports = await _userHierarchyRepo.GetDirectReportsAsync(user.UserId, ct);

        //    if (reports.Any())
        //    {
        //        var teamList = new List<TeamWiseUserDto>();

        //        foreach (var group in reports.GroupBy(r => new { r.TeamId, r.Team?.TeamName }))
        //        {
        //            var teamUsers = new List<ManagerTeamResponseDto>();


        //            foreach (var report in group)
        //            {
        //                var childDto = await BuildUserTreeAsync(report, ct);
        //                teamUsers.Add(childDto);
        //            }

        //            teamList.Add(new TeamWiseUserDto
        //            {
        //                TeamId = group.Key.TeamId ?? 0,
        //                TeamName = group.Key.TeamName ?? "Unknown",
        //                Users = teamUsers
        //            });
        //        }

        //        dto.Teams = teamList;
        //    }

        //    return dto;
        //}


        public async Task<ManagerTeamResponseDto?> GetManagerAndTeamsAsync(int userId, CancellationToken ct = default)
        {
            var user = await _userHierarchyRepo.GetByIdAsync(userId, ct);
            if (user == null) return null;

            var rootManager = await GetTopManagerAsync(user, ct, new HashSet<int>());
            return await BuildUserTreeAsync(rootManager, ct, new HashSet<int>());
        }

        private async Task<User> GetTopManagerAsync(User user, CancellationToken ct, HashSet<int> visited)
        {
            if (!visited.Add(user.UserId))
                return user; // stop loop if already visited (circular reference)

            if (!user.ReportingTo.HasValue) return user;

            var manager = await _userHierarchyRepo.GetByIdAsync(user.ReportingTo.Value, ct);
            if (manager == null) return user;

            return await GetTopManagerAsync(manager, ct, visited);
        }

        private async Task<ManagerTeamResponseDto> BuildUserTreeAsync(User user, CancellationToken ct, HashSet<int> visited)
        {
            if (!visited.Add(user.UserId))
            {
                // Prevent infinite loop by returning basic node
                return new ManagerTeamResponseDto
                {
                    User = MapToDto(user),
                    Teams = new List<TeamWiseUserDto>() // no children
                };
            }

            var dto = new ManagerTeamResponseDto
            {
                User = MapToDto(user),
                Teams = new List<TeamWiseUserDto>()
            };

            var reports = await _userHierarchyRepo.GetDirectReportsAsync(user.UserId, ct);
            reports = reports?.Where(r => r.UserId != user.UserId).ToList();
            if (reports != null && reports.Any())
            {
                var teamList = new List<TeamWiseUserDto>();

                foreach (var group in reports.GroupBy(r => new { r.TeamId, r.Team?.TeamName }))
                {
                    var teamUsers = new List<ManagerTeamResponseDto>();

                    foreach (var report in group)
                    {
                        var childDto = await BuildUserTreeAsync(report, ct, visited);
                        teamUsers.Add(childDto);
                    }

                    teamList.Add(new TeamWiseUserDto
                    {
                        TeamId = group.Key.TeamId ?? 0,
                        TeamName = group.Key.TeamName ?? $"Team-{group.Key.TeamId ?? 0}",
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
                DesignationName = user.Designation?.DesignationName,
                ProfileImage = user.ProfileImage
            };
        }
        public async Task<List<UserCardDto>> GetAllUsersAsync(Guid? companyId = null, int? branchId = null, int? departmentId = null, CancellationToken ct = default)
        {
            return await _userHierarchyRepo.GetAllUsersAsync(companyId,branchId,departmentId, ct);
        }
    }
}
