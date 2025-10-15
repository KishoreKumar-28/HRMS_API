using HRMS_Domain.Models.DTOs.AssignShift;
using Microsoft.AspNetCore.Http;

namespace HRMS_Application.Interfaces.AssignShiftUser
{
    public interface IAssignShiftService
    {
        Task<ShiftAssignmentResultDto> AddAssignShift(AssignShiftDto dto, int userId, CancellationToken cancellationToken = default);

        Task UpdateAssignShift(UpdateAssignShiftDto dto, int userId, CancellationToken cancellationToken = default);

        Task<(IEnumerable<AssignShiftResponseDto> Data, int TotalCount)> GetAssignShifts(
           int? assignShiftId = null,
           string? searchTerm = null,
           int? employeeId = null,
           DateTime? fromDate = null,
           DateTime? toDate = null,
           int pageNumber = 1,
           int pageSize = 10,
           CancellationToken cancellationToken = default);



        Task DeleteAssignShift(int assignShiftId, int userId, CancellationToken cancellationToken = default);

        Task BulkUploadAssignShiftsFromExcelFile(UploadExcelDto dto, int createdByUserId, CancellationToken cancellationToken = default);



    }
}
