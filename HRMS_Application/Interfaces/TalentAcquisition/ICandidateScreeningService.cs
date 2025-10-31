using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.TalentAcquisition
{
    public interface ICandidateScreeningService
    {
        Task<PagedResult<CandidateScreeningDto>> GetCandidateListAsync(
      int loggedInUserId,
      int? candidateId = null,
      int? mrfId = null,
      bool? isActive = null,
      string? searchText = null,
      int pageNo = 1,
      int pageSize = 10,
      CancellationToken ct = default);

        Task<bool> CreateCandidateAsync(CandidateScreeningInDto dto, int loggedInUserId, CancellationToken ct = default);

        Task<bool> UpdateCandidateAsync(CandidateScreeningInDto dto, int loggedInUserId, CancellationToken ct = default);

        Task<bool> DeleteCandidateAsync(int candidateId, int loggedInUserId, CancellationToken ct = default);
        Task<PagedResult<CandidateScreeningDtos>> GetCandidateListAsyncs(
      int loggedInUserId,
      Guid companyId,
      short branchId,
      int? candidateId = null,
      int? mrfId = null,
      int? statusId = null,
      string? searchText = null,
      int pageNo = 1,
      int pageSize = 10,
      CancellationToken ct = default);
        Task<bool> ApproveCandidateAsync(int loggedInUserId, CandidateApprovalRequest request, CancellationToken ct = default);
        Task<ApprovalResponse> ApproveWholeCandidateAsync(
     int loggedInUserId,
     CandidateWholeApprovalRequest request,
     CancellationToken ct = default);
        Task<bool> UpdateCandidateOverallStatusAsync(int loggedInUserId, UpdateCandidateOverallStatusRequest request, CancellationToken ct = default);
    }

}
