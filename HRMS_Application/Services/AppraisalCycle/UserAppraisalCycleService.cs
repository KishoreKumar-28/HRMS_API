using HRMS_Application.Interfaces.AppraisalCycle;
using HRMS_Domain.Models.DTOs.AppraisalCycle;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.AppraisalCycle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.AppraisalCycle
{
    public class UserAppraisalCycleService : IUserAppraisalCycleService
    {
        private readonly IUserAppraisalCycleRepository _repo;
        private readonly IAppraisalCycleRepository _cycleRepo;

        public UserAppraisalCycleService(
            IUserAppraisalCycleRepository repo,
            IAppraisalCycleRepository cycleRepo)
        {
            _repo = repo;
            _cycleRepo = cycleRepo;
        }

        public async Task<List<EligibleEmployeeDto>> GetEligibleEmployeesAsync(
            Guid companyId,
            CancellationToken ct)
        {
            var users = await _repo.GetEligibleEmployeesAsync(companyId, ct);

            return users.Select(u => new EligibleEmployeeDto
            {
                UserId = u.UserId,
                UserName = u.UserName,
                EmployeeCode = u.EmployeeCode,
                Department = u.Department?.DepartmentName,
                Designation = u.Designation?.DesignationName
            }).ToList();
        }

        public async Task AssignCycleToEmployeesAsync(
            AssignAppraisalCycleDto dto,
            int hrUserId,
            CancellationToken ct)
        {
            if (dto.UserIds == null || !dto.UserIds.Any())
                throw new InvalidOperationException("No employees selected for assignment.");

            // Verify the cycle exists and is active
            var cycle = await _cycleRepo.GetCycleByIdAsync(dto.CycleId, ct);
            if (cycle == null)
                throw new KeyNotFoundException($"Appraisal cycle with ID {dto.CycleId} not found or inactive.");

            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            if (cycle.CycleEndDate < today)
                throw new InvalidOperationException(
                    "Cannot assign employees to a past appraisal cycle.");

            // Handle Transitions: Find any currently active mappings for these users and deactivate them
            var existingActiveMappings = await _repo.GetActiveMappingsForUsersAsync(dto.UserIds, ct);
            if (existingActiveMappings.Any())
            {
                foreach (var mapping in existingActiveMappings)
                {
                    mapping.IsActive = false;
                }
                await _repo.UpdateUserAppraisalCyclesBulkAsync(existingActiveMappings, ct);
            }

            // Create new mappings
            var newMappings = dto.UserIds.Select(userId => new UserAppraisalCycle
            {
                UserId = userId,
                CycleId = dto.CycleId,
                IsActive = true,
                MappedBy = hrUserId,
                MappedAt = DateTime.UtcNow
            }).ToList();

            await _repo.AddUserAppraisalCyclesBulkAsync(newMappings, ct);
        }

        public async Task<AssignedUserPagedDto> GetAssignedUsersForCycleAsync(
            int cycleId,
            Guid companyId,
            string? search,
            int pageNo,
            int pageSize,
            CancellationToken ct)
        {
            var (items, totalCount) = await _repo.GetAssignedUsersAsync(cycleId, companyId, search, pageNo, pageSize, ct);

            return new AssignedUserPagedDto
            {
                Items = items.Select(uac => new AssignedUserDto
                {
                    UserId = uac.UserId,
                    UserName = uac.User.UserName,
                    EmployeeCode = uac.User.EmployeeCode,
                    Department = uac.User.Department?.DepartmentName,
                    Designation = uac.User.Designation?.DesignationName,
                    MappedAt = uac.MappedAt
                }).ToList(),
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }
    }
}
