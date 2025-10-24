using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.TalentAcquisition
{
    public interface InterviewModeData
    {
        Task<PagedResult<InterviewModeDto>> GetInterviewModesAsync(
            int? id,
            string? name,
            bool? isActive,
            int? pageNo,
            int? pageSize,
            string sortOrder = "asc",
            CancellationToken ct = default);

        Task<int> AddInterviewModeAsync(
            string name,
            int createdByUserId,
            CancellationToken ct = default);

        Task<bool> UpdateInterviewModeAsync(
            int id,
            string name,
            int editedByUserId,
            CancellationToken ct = default);

        Task<bool> DeleteInterviewModeAsync(
            int id,
            int editedByUserId,
            string? reason = null,
            CancellationToken ct = default);
    }
}
