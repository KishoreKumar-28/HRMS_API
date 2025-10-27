using HRMS_Domain.Models.DTOs.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Attendance
{
    public interface ICompOffService
    {
        Task<PagedResult<CompOffDetailsDto>> GetMyCompOffsAsync(int userId, CompOffFilterDto filter, CancellationToken ct);
        Task<PagedResult<CompOffDetailsDto>> GetPendingApprovalsPagedAsync(int reviewerId, CompOffFilterDto filter, CancellationToken ct);
        Task CreateAsync(int userId, DateOnly workDate, decimal workedHours, decimal requiredHours, CancellationToken ct);
        Task ReviewAsync(CompOffReviewDto dto, int reviewerId, CancellationToken ct);
    }
}
