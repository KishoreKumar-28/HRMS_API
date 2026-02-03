using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.TalentAcquisition
{
    public interface ICandidateScreeningRepo
    {
        Task<(IEnumerable<CandidateScreening> Candidates, int TotalCount)> GetCandidateListAsync(
       int? candidateId = null,
       int? mrfId = null,
       bool isActive = true, // default only active
       int pageNo = 1,
       int pageSize = 10,
       CancellationToken ct = default);

        Task<CandidateScreening?> GetByIdAsync(int candidateId, CancellationToken ct = default);

        Task SaveAsync(CandidateScreening entity, CancellationToken ct = default);

        Task UpdateAsync(CandidateScreening entity, CancellationToken ct = default);

        Task DeleteAsync(CandidateScreening entity, CancellationToken ct = default);
        Task<(IEnumerable<CandidateScreening> Candidates, int TotalCount)> GetCandidateListAsyncs(int userId,
      Guid companyId,
      short branchId,
      int? candidateId = null,
      int? mrfId = null,
      bool? isActive = true,
      int? statusId = null,
      string? searchText = null,
      int pageNo = 1,
      int pageSize = 10,
      CancellationToken ct = default);
        Task SaveAsync(CancellationToken ct = default);
        Task<bool> ApproveWholeCandidateAsync(
      CandidateScreening candidate,
      TempUser? userToCreate = null,
      CancellationToken ct = default);
        Task<bool> IsApprovedByHrManagerAsync(int candidateId, CancellationToken ct = default);
        Task<int?> GetNoOfPositionsAsync(int mrfId, CancellationToken ct = default);
        Task<int> GetActiveCandidateCountByMrfIdAsync(int mrfId, CancellationToken ct = default);
        Task<bool> UpdateOverallStatusAsync(CancellationToken ct = default);


        Task<CandidateExperience?> GetByExperienceIdAsync(int experienceId, CancellationToken ct = default);
        Task<IEnumerable<CandidateExperience>> GetByCandidateIdAsync(int candidateId, CancellationToken ct = default);
        Task AddRangeAsync(IEnumerable<CandidateExperience> entities, CancellationToken ct = default);

        Task UpdateAsync(CandidateExperience entity, CancellationToken ct = default);
        Task SaveChangesAsync(CancellationToken ct = default);
        /// <summary>
        /// Add a CandidateOfferStatus record.
        /// </summary>
        Task<CandidateOfferStatus> AddAsync(CandidateOfferStatus entity, CancellationToken ct = default);
        Task<TempUser?> getTempUser(int candudateId);
        Task<int> GetNextTempUserIdAsync();
        Task AddCandidate(TempUser entity, CancellationToken ct);

        Task<string> IsPreofferReleased(int userId, CancellationToken ct = default);
        Task<string> IsPreofferUpdateStatus(int tempUserId, CancellationToken ct = default);
        Task<TempUser?> GetTempUserByCandidateIdAsync(int candidateId, CancellationToken ct = default);
        Task<bool> UpdateTempUserPasswordAsync(int tempUserId, string newPasswordHash, CancellationToken ct = default);
    }
}
