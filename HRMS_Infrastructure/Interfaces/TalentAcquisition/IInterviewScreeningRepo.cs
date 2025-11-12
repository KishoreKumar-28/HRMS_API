using HRMS_Domain.Models.Entity;


namespace HRMS_Infrastructure.Interfaces.TalentAcquisition
{
    public interface IInterviewRepository
    {
        Task<(IEnumerable<CandidateScreening>, int)> GetCandidatesWithInterviewsAsync(
      int? candidateScreeningId,
      bool? isActive,
      int? interviewStatusId, // renamed for clarity
      string? searchText,
      Guid companyId,
      short? branchId,
      int pageNo,
      int pageSize,
      CancellationToken ct = default);

        Task<Interview?> GetByIdAsync(int interviewId, CancellationToken ct = default);

        Task SaveAsync(Interview entity, CancellationToken ct = default);
        Task<bool> IsInterviewerBusyAsync(
      int interviewerId,
      DateOnly scheduledDate,
      string fromTime,
      string toTime,
      int? excludeInterviewId = null, // Add this to exclude the interview being updated
      CancellationToken ct = default);
        Task<string> GetInterviewModeNameAsync(short interviewModeId, CancellationToken ct = default);
        Task UpdateAsync(Interview entity, CancellationToken ct = default);
        Task<List<Interview>> GetInterviewsByInterviewerAsync(
    int loggedInUserId,
    int? candidateId = null,
    int? interviewId = null,
    bool? isActive = true,
    int? statusId = null,
    bool? isInterviewComplete = null,
    string? searchText = null,
    CancellationToken ct = default);
        Task<bool> UpdateFeedbackAndStatusAsync(
      int interviewId,
      string feedback,
      int statusId,
      int loggedInUserId,
      CancellationToken ct = default);
        Task<(string CandidateName, string Email)> GetCandidateEmailAsync(int candidateId, CancellationToken ct = default);
        Task<(string UserName, string Email)> GetUserEmailAsync(int userId, CancellationToken ct = default);
        Task<int?> GetCandidateStatusIdAsync(int candidateId, CancellationToken ct);
        Task<bool> HasRejectedInterviewAsync(int candidateScreeningId, CancellationToken ct);
    }
}
