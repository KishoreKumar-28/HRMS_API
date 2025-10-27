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
        Task<List<CompOffDetailsDto>> GetByUserAsync(int userId, CancellationToken ct);
        Task<List<CompOffDetailsDto>> GetPendingApprovalsAsync(int reviewerId, CancellationToken ct);
        Task CreateAsync(int userId, DateOnly workDate, decimal workedHours, decimal requiredHours, CancellationToken ct);
        Task ReviewAsync(CompOffReviewDto dto, int reviewerId, CancellationToken ct);
    }
}
