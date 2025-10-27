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
        Task<IEnumerable<Interviewmode>> GetInterviewModesAsync(
            int? id,
            string? name,
            bool? isActive,
            string? sortOrder = "asc",
            CancellationToken ct = default);

        Task<Interviewmode?> GetInterviewModeByIdAsync(
            int id,
            CancellationToken ct = default);

        Task<Interviewmode> AddInterviewModeAsync(
            Interviewmode entity,
            CancellationToken ct = default);

        Task UpdateInterviewModeAsync(
            Interviewmode entity,
            CancellationToken ct = default);

        //Task<bool> IsInterviewModeUsedAsync(
        //    int id,
        //    CancellationToken ct = default);
    }
}
