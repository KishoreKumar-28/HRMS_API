using HRMS_Domain.Models.DTOs.AssignShift;

namespace HRMS_Application.Interfaces.AssignShiftUser
{
    public interface IAssignShiftService
    {
        /// <summary>
        /// Adds shift assignments for multiple users across a date range.
        /// </summary>
        Task<ShiftAssignmentResultDto> AddAssignShift(
            AssignShiftDto dto,
            int createdByUserId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves assigned shifts with optional filtering and pagination.
        /// </summary>
        Task<(IEnumerable<AssignShiftResponseDto> Data, int TotalCount)> GetAssignShifts(
            int? assignShiftId = null,
            string? searchTerm = null,
            int? employeeId = null,
            DateOnly? fromDate = null,
            DateOnly? toDate = null,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates existing shift assignments for specified users and date range.
        /// </summary>
        Task UpdateAssignShift(
            UpdateAssignShiftDto dto,
            int editedByUserId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Soft deletes a shift assignment.
        /// </summary>
        Task DeleteAssignShift(
            int assignShiftId,
            int userId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Bulk uploads shift assignments from an Excel file.
        /// </summary>
        Task BulkUploadAssignShiftsFromExcelFile(
            UploadExcelDto dto,
            int createdByUserId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Gets the list of users reporting to a specific manager.
        /// </summary>
        Task<List<ReportingUserDto>> GetReportingUsersAsync(
            int managerId,
            CancellationToken cancellationToken = default);
    }
}