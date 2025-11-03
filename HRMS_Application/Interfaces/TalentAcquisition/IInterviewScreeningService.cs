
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
        Task<PagedResult<CandidateScreeningDto>> GetCandidatesWithInterviewsAsync(
      int? candidateScreeningId,
      bool? isActive,
      int? interviewStatusId,
      string? searchText,
      int pageNo,
      int pageSize,
      Guid companyId,
      short? branchId,
      CancellationToken ct = default);

        Task<bool> CreateInterviewAsync(InterviewCreateDto dto, int loggedInUserId, CancellationToken ct = default);

        Task<bool> UpdateInterviewAsync(InterviewUpdateDto dto, int loggedInUserId, CancellationToken ct = default);

        Task<bool> DeleteInterviewAsync(
     int interviewId,
     int loggedInUserId,
     string? reasonToDelete, // pass reason from header
     CancellationToken ct = default);
        Task<PagedResult<CandidateWithInterviewsDto>> GetCandidateInterviewsWithFeedbackAsync(
     int loggedInUserId,
     int? candidateId = null,
     int? interviewId = null,
     bool? isActive = true,
     int? statusId = null,
     bool? isInterviewComplete = null,  
     string? searchText = null,
     int pageNo = 1,
     int pageSize = 10,
     CancellationToken ct = default);
        Task<bool> UpdateInterviewFeedbackAsync(
      UpdateInterviewFeedbackDto dto,
      int loggedInUserId,
      CancellationToken ct = default);
    }
}
