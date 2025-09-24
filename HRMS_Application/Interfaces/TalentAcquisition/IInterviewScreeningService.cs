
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

        Task<bool> UpdateInterviewAsync(InterviewUpdateDto dto, int interviewId, int loggedInUserId, CancellationToken ct = default);

        Task<bool> DeleteInterviewAsync(int interviewId, int loggedInUserId, CancellationToken ct = default);
        Task<PagedResult<InterviewDto>> GetInterviewsForPrimaryInterviewerAsync(
    int primaryInterviewerId, bool? isActive, int pageNo, int pageSize, CancellationToken ct = default);
        Task<bool> UpdateInterviewFeedbackAsync(
      UpdateInterviewFeedbackDto dto,
      int loggedInUserId,
      CancellationToken ct = default);
    }
}
