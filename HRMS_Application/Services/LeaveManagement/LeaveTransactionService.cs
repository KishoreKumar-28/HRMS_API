using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeaveTransactionService : ILeaveTransactionService
    {
        private readonly ILeaveTransactionRepository _repository;
        private readonly HRMSDbContext _context;
        private readonly IUserManagementService _userManagementService;

        public LeaveTransactionService(ILeaveTransactionRepository repository, IUserManagementService userManagementService, HRMSDbContext context)
        {
            _repository = repository;
            _context = context;
            _userManagementService = userManagementService;
        }
        public async Task<LeaveTransactionDto> CreateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto)
        {
            var createdEntity = await _repository.CreateLeaveTransactionAsync(leaveTransactionDto);

            return new LeaveTransactionDto
            {
                LeaveTransactionId = createdEntity.LeaveTransactionId,
                EmpId = createdEntity.EmpId,
                LeaveTypeId = createdEntity.LeaveTypeId,
                FromDate = createdEntity.FromDate,
                FromLeaveDayPart = createdEntity.FromLeaveDayPart,
                ToDate = createdEntity.ToDate,
                ToLeaveDayPart = createdEntity.ToLeaveDayPart,
                NumberOfDays = createdEntity.NumberOfDays,
                LeaveReason = createdEntity.LeaveReason,
                LeaveDetail = createdEntity.LeaveDetail,
                LeaveStatus = createdEntity.LeaveStatus,
                StatusChangedBy = createdEntity.StatusChangedBy,
                IsActive = createdEntity.IsActive,
                CreatedBy = createdEntity.CreatedBy,
                EditedBy = createdEntity.EditedBy,
                CreatedAt = createdEntity.CreatedAt,
                UpdatedAt = createdEntity.UpdatedAt,
                AuditId = createdEntity.AuditId
            };
        }

        public async Task<bool> DeleteLeaveTransactionAsync(long leaveTransactionId, int deletedBy)
        {
            return await _repository.DeleteLeaveTransactionAsync(leaveTransactionId, deletedBy);
        }

        public async Task<PagedResult<LeaveTransactionDto>> GetLeaveTransactionsAsync(LeaveHistoryQuery leaveHistoryQuery)
        {
            var query = await _repository.QueryLeaveTransactions();

            // Filter by employee
            if (leaveHistoryQuery.EmpId.HasValue && leaveHistoryQuery.EmpId > 0)
                query = query.Where(t => t.EmpId == leaveHistoryQuery.EmpId.Value);

            // Filter by reporting manager
            if (leaveHistoryQuery.ReportingManagerId.HasValue)
            {
                var employeeList = await _userManagementService.GetUserListAsync(
                                       reportingToId: leaveHistoryQuery.ReportingManagerId.Value
                                   ) ?? new List<UserDto>();

                var employeeIdList = employeeList.Select(e => e.UserId).ToList();

                if (employeeIdList.Count != 0)
                    query = query.Where(t => employeeIdList.Contains(t.EmpId));
            }

            // Filter by status
            if (leaveHistoryQuery.Status.HasValue)
                query = query.Where(t => t.LeaveStatus == leaveHistoryQuery.Status.Value);

            // Sorting
            if (!string.IsNullOrWhiteSpace(leaveHistoryQuery.SortBy))
            {
                query = leaveHistoryQuery.SortOrder?.ToLower() == "desc"
                    ? query.OrderByDescending(e => EF.Property<object>(e, leaveHistoryQuery.SortBy))
                    : query.OrderBy(e => EF.Property<object>(e, leaveHistoryQuery.SortBy));
            }
            else
            {
                query = query.OrderByDescending(t => t.CreatedAt);
            }

            // Count before paging
            var totalCount = await query.CountAsync();

            if (leaveHistoryQuery.PageSize > 0)
            {
                query = query
                    .Skip(((leaveHistoryQuery.PageNumber) - 1) * leaveHistoryQuery.PageSize)
                    .Take(leaveHistoryQuery.PageSize);
            }

            var items = await query.ToListAsync();

            return new PagedResult<LeaveTransactionDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNo = leaveHistoryQuery.PageNumber,
                PageSize = leaveHistoryQuery.PageSize
            };
        }

        public async Task<LeaveTransactionDto> GetLeaveTransactionByIdAsync(long id)
        {
            return await _repository.GetLeaveTransactionByIdAsync(id);
        }

        public async Task<LeaveTransactionDto> UpdateLeaveTransactionAsync(LeaveTransactionDto leaveTransactionDto)
        {
            var updatedEntity = await _repository.UpdateLeaveTransactionAsync(leaveTransactionDto);

            return new LeaveTransactionDto
            {
                LeaveTransactionId = updatedEntity.LeaveTransactionId,
                EmpId = updatedEntity.EmpId,
                LeaveTypeId = updatedEntity.LeaveTypeId,
                FromDate = updatedEntity.FromDate,
                FromLeaveDayPart = updatedEntity.FromLeaveDayPart,
                ToDate = updatedEntity.ToDate,
                ToLeaveDayPart = updatedEntity.ToLeaveDayPart,
                NumberOfDays = updatedEntity.NumberOfDays,
                LeaveReason = updatedEntity.LeaveReason,
                LeaveDetail = updatedEntity.LeaveDetail,
                LeaveStatus = updatedEntity.LeaveStatus,
                StatusChangedBy = updatedEntity.StatusChangedBy,
                IsActive = updatedEntity.IsActive,
                CreatedBy = updatedEntity.CreatedBy,
                EditedBy = updatedEntity.EditedBy,
                CreatedAt = updatedEntity.CreatedAt,
                UpdatedAt = updatedEntity.UpdatedAt,
                AuditId = updatedEntity.AuditId
            };
        }

        public async Task<IEnumerable<LeaveTransactionDto>> GetLeaveTransactionsByEmployeeIdAsync(long empId)
        {
            // order by CreatedAt descending in repository method
            var leaveTransactions = await _repository.GetLeaveTransactionsByEmployeeIdAsync(empId);
            leaveTransactions = leaveTransactions.OrderByDescending(x => x.CreatedAt);
            return leaveTransactions;
        }
    }
}
