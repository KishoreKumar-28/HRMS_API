using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.TalentAcquisition
{
    public interface InterviewModeRepo
    {
        Task<IEnumerable<InterviewMode>> GetInterviewModesAsync(
            int? id,
            string? name,
            bool? isActive,
            string? sortOrder = "asc",
            CancellationToken ct = default);

        Task<InterviewMode?> GetInterviewModeByIdAsync(
            int id,
            CancellationToken ct = default);

        Task<InterviewMode> AddInterviewModeAsync(
            InterviewMode entity,
            CancellationToken ct = default);

        Task UpdateInterviewModeAsync(
            InterviewMode entity,
            CancellationToken ct = default);

        //Task<bool> IsInterviewModeUsedAsync(
        //    int id,
        //    CancellationToken ct = default);
    }
}
