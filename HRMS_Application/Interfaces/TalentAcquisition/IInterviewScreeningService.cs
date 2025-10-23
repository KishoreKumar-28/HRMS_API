
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.TalentAcquisition
{
    public interface IInterviewService
    {
        Task<PagedResult<InterviewDto>> GetInterviewListAsync(
             int? interviewId, int? candidateScreeningId, bool? isActive,
             int pageNo, int pageSize, CancellationToken ct = default);

        Task<bool> CreateInterviewAsync(InterviewCreateDto dto, int loggedInUserId, CancellationToken ct = default);

        Task<bool> UpdateInterviewAsync(InterviewUpdateDto dto, int loggedInUserId, CancellationToken ct = default);

        Task<bool> DeleteInterviewAsync(int interviewId, int loggedInUserId, CancellationToken ct = default);
        Task<List<CandidateWithInterviewsDto>> GetCandidateInterviewsWithFeedbackAsync(
    int loggedInUserId, int? candidateId = null, bool? isActive = true, CancellationToken ct = default);
        Task<bool> UpdateInterviewFeedbackAsync(
      UpdateInterviewFeedbackDto dto,
      int loggedInUserId,
      CancellationToken ct = default);
    }
}
