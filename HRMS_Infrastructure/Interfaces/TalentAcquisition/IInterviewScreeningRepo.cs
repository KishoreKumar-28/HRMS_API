using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.TalentAcquisition
{
    public interface IInterviewRepository
    {
        Task<(IEnumerable<Interview>, int)> GetInterviewListAsync(
            int? interviewId, int? candidateScreeningId, bool? isActive,
            int pageNo, int pageSize, CancellationToken ct = default);

        Task<Interview?> GetByIdAsync(int interviewId, CancellationToken ct = default);

        Task SaveAsync(Interview entity, CancellationToken ct = default);

        Task UpdateAsync(Interview entity, CancellationToken ct = default);
        Task<(IEnumerable<Interview> Interviews, int TotalCount)> GetInterviewByPrimaryInterviewerAsync(
          int loggedInUserId,
          bool? isActive = null,
          int pageNo = 1,
          int pageSize = 10,
          CancellationToken ct = default);
        Task<bool> UpdateFeedbackAndStatusAsync(
      int interviewId,
      string feedback,
      int statusId,
      int loggedInUserId,
      CancellationToken ct = default);
        Task<(string CandidateName, string Email)> GetCandidateEmailAsync(int candidateId, CancellationToken ct = default);
        Task<(string UserName, string Email)> GetUserEmailAsync(int userId, CancellationToken ct = default);
    }
}
