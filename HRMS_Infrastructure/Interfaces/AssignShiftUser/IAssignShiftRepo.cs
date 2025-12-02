using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.AssignShiftUser
{
    public interface IAssignShiftRepo
    {
        // Check operations
        Task<bool> IsShiftAlreadyAssignedAsync(int userId, DateOnly shiftDate, CancellationToken cancellationToken = default);
        Task<bool> ShiftExistsAsync(int shiftId, CancellationToken cancellationToken = default);

        // User operations
        Task<UserBasicInfoDto?> GetUserBasicInfoAsync(int userId, CancellationToken cancellationToken = default);
        Task<List<UserBasicInfoDto>> GetActiveUsersByIdsAsync(List<int> userIds, CancellationToken cancellationToken = default);
        Task<Dictionary<string, UserCompanyBranchDto>> GetUsersByEmployeeCodesAsync(List<string> employeeCodes, CancellationToken cancellationToken = default);
        Task<List<ReportingUserDto>> GetReportingUsersAsync(int managerId, CancellationToken cancellationToken = default);

        // Shift operations
        Task<string?> GetShiftNameAsync(int shiftId, CancellationToken cancellationToken = default);
        Task<string?> GetShiftCodeAsync(int shiftId, CancellationToken cancellationToken = default);
        Task<Dictionary<string, short>> GetShiftsByCodesAsync(
         List<string> shiftCodes,
         Guid companyId,
         CancellationToken cancellationToken = default);


        // AssignShift CRUD
        Task AddAssignShiftAsync(AssignShift entity, CancellationToken cancellationToken = default);
        Task AddMultipleAssignShiftsAsync(IEnumerable<AssignShift> shifts, CancellationToken cancellationToken = default);
        Task UpdateAssignShiftAsync(AssignShift entity, CancellationToken cancellationToken = default);
        Task UpdateMultipleAssignShiftsAsync(IEnumerable<AssignShift> shifts, CancellationToken cancellationToken = default);
        Task<AssignShift?> GetAssignShiftByIdAsync(int assignShiftId, CancellationToken cancellationToken = default);

        // Query operations
        Task<PagedResult<AssignShiftResponseDto>> GetAssignShiftsAsync(
        int? assignShiftId,
        string? searchTerm,
        List<int>? allowedEmployeeIds,
        DateOnly start,
        DateOnly end,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

        Task<List<ExistingShiftDto>> GetExistingShiftsAsync(
            List<int> userIds,
            DateOnly fromDate,
            DateOnly toDate,
            CancellationToken cancellationToken = default);

        // Audit operations
        Task<int> AddAuditLogAsync(AuditLog auditLog, CancellationToken cancellationToken = default);
        Task AddMultipleAuditLogsAsync(IEnumerable<AuditLog> auditLogs, CancellationToken cancellationToken = default);
        Task<AssignShift?> GetActiveShiftByUserAndDateAsync(
        int userId,
        DateOnly shiftDate,
        CancellationToken cancellationToken = default);
        Task<(string ShiftName, decimal StartTime, decimal EndTime)> GetShiftDetailsAsync(int shiftId, CancellationToken cancellationToken = default);
    }


}