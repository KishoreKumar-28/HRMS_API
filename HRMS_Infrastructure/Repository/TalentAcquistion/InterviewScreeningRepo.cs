using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.EntityFrameworkCore;
using SendGrid.Helpers.Mail;

namespace HRMS_Infrastructure.Repository.TalentAcquisition
{
    public class InterviewRepository : IInterviewRepository
    {
        private readonly HRMSDbContext _dbContext;
        public InterviewRepository(HRMSDbContext dbContext) => _dbContext = dbContext;

        public async Task<(IEnumerable<CandidateScreening>, int)> GetCandidatesWithInterviewsAsync(
        int? candidateScreeningId,
        bool? isActive,
        int? interviewStatusId,
        string? searchText,
        Guid companyId,
        short? branchId,
        int pageNo,
        int pageSize,
        CancellationToken ct = default)
        {
            var query = _dbContext.CandidateScreenings
                .Include(c => c.Status)                     
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.Status)             
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.InterviewMode)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.PrimaryInterviewerNavigation)
                .Include(c => c.Interviews)
                    .ThenInclude(i => i.SecondaryInterviewerNavigation)
                .AsQueryable()
            .Include(c => c.CandidateExperiences)
    .AsQueryable();
            // Filter by company & branch
            query = query.Where(c => c.CompanyId == companyId && c.BranchId == branchId);

            if (candidateScreeningId.HasValue)
                query = query.Where(c => c.CandidateId == candidateScreeningId.Value);

            if (isActive.HasValue)
                query = query.Where(c => c.IsActive == isActive.Value);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                searchText = searchText.ToLower();
                query = query.Where(c =>
                    c.CandidateName.ToLower().Contains(searchText) ||
                    c.EmailId.ToLower().Contains(searchText) 
                   );
            }

            // Optional filter by Interview Status
            if (interviewStatusId.HasValue)
                query = query.Where(c => c.Interviews.Any(i => i.StatusId == interviewStatusId.Value));

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);
        }


        public async Task<Interview?> GetByIdAsync(int interviewId, CancellationToken ct = default)
        {
            return await _dbContext.Interviews
                .Include(i => i.CandidateScreening)
                .FirstOrDefaultAsync(i => i.InterviewId == interviewId, ct);
        }
        public async Task<string> GetInterviewModeNameAsync(short interviewModeId, CancellationToken ct = default)
        {
            var mode = await _dbContext.InterviewModes
                .Where(x => x.InterviewModeId == interviewModeId)
                .Select(x => x.InterviewModeName)
                .FirstOrDefaultAsync(ct);

            return mode ?? "Unknown Mode";
        }

        public async Task SaveAsync(Interview entity, CancellationToken ct = default)
        {
            
            var status = await _dbContext.Statuses
                .FirstOrDefaultAsync(x => x.StatusAction == "Initiate", ct);

            if (status == null)
                throw new Exception("Initiate status not found in the database.");

            entity.StatusId = status.StatusId;

            await _dbContext.Interviews.AddAsync(entity, ct);
            await _dbContext.SaveChangesAsync(ct);
        }
        public async Task<bool> IsInterviewerBusyAsync(
    int interviewerId,
    DateOnly scheduledDate,
    string fromTime,
    string toTime,
    int? excludeInterviewId = null,
    CancellationToken ct = default)
        {
            // Validate input time formats (expect ISO 8601)
            if (!DateTime.TryParse(fromTime, null, System.Globalization.DateTimeStyles.RoundtripKind, out var fromTimeUtc) ||
                !DateTime.TryParse(toTime, null, System.Globalization.DateTimeStyles.RoundtripKind, out var toTimeUtc))
                throw new ArgumentException("Invalid time format. Expected ISO 8601 (e.g., 2025-10-27T18:35:00.000Z).");

            // Convert to UTC for consistent comparison
            fromTimeUtc = fromTimeUtc.ToUniversalTime();
            toTimeUtc = toTimeUtc.ToUniversalTime();

            // Fetch all active interviews involving this interviewer with the SAME ScheduledDate
            var interviews = await _dbContext.Interviews
                .Where(x => x.IsActive &&
                            x.ScheduledDate == scheduledDate && // IMPORTANT: Check same ScheduledDate
                            (x.PrimaryInterviewer == interviewerId || x.SecondaryInterviewer == interviewerId) &&
                            (!excludeInterviewId.HasValue || x.InterviewId != excludeInterviewId.Value))
                .ToListAsync(ct);

            foreach (var i in interviews)
            {
                if (string.IsNullOrWhiteSpace(i.FromTime) || string.IsNullOrWhiteSpace(i.ToTime))
                    continue;

                if (!DateTime.TryParse(i.FromTime, null, System.Globalization.DateTimeStyles.RoundtripKind, out var existingFrom) ||
                    !DateTime.TryParse(i.ToTime, null, System.Globalization.DateTimeStyles.RoundtripKind, out var existingTo))
                {
                    // Block scheduling if stored data is invalid
                    return true;
                }

                // Convert to UTC for consistent comparison
                existingFrom = existingFrom.ToUniversalTime();
                existingTo = existingTo.ToUniversalTime();

                // Check for overlap using full datetime comparison
                bool overlaps = fromTimeUtc < existingTo && toTimeUtc > existingFrom;

                if (overlaps)
                    return true;
            }

            return false;
        }
        public async Task UpdateAsync(Interview entity, CancellationToken ct = default)
        {
            _dbContext.Interviews.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }

        public async Task<List<Interview>> GetInterviewsByInterviewerAsync(
    int loggedInUserId,
    int? candidateId = null,
    int? interviewId = null,
    bool? isActive = true,
    int? statusId = null,
    bool? isInterviewComplete = null,  
    string? searchText = null,
    CancellationToken ct = default)
        {
            var query = _dbContext.Interviews
                .Include(i => i.Status)
                .Include(i => i.InterviewMode)
                .Include(i => i.PrimaryInterviewerNavigation)
                .Include(i => i.SecondaryInterviewerNavigation)
                .Include(i => i.CandidateScreening)
            .ThenInclude(cs => cs.CandidateExperiences)

                .Include(i => i.CandidateScreening)
                    .ThenInclude(cs => cs.Status)
                .Include(i => i.CandidateScreening)
                    .ThenInclude(cs => cs.CreatedByNavigation)
                .Include(i => i.CandidateScreening)
                    .ThenInclude(cs => cs.EditedByNavigation)
                .Where(i => i.PrimaryInterviewer == loggedInUserId
                         || i.SecondaryInterviewer == loggedInUserId);

            if (isActive.HasValue)
                query = query.Where(i => i.IsActive == isActive.Value);

            if (candidateId.HasValue)
                query = query.Where(i => i.CandidateScreeningId == candidateId.Value);

            if (interviewId.HasValue)
                query = query.Where(i => i.InterviewId == interviewId.Value);

            if (statusId.HasValue)
                query = query.Where(i => i.StatusId == statusId.Value);

            
            if (isInterviewComplete.HasValue)
            {
                if (isInterviewComplete.Value)
                {
                    query = query.Where(i => i.IsInterviewComplete == true);
                }
                else
                {
                    query = query.Where(i => i.IsInterviewComplete == false || i.IsInterviewComplete == null);
                }
            }

            if (!string.IsNullOrEmpty(searchText))
            {
                searchText = searchText.ToLower();
                query = query.Where(i =>
                    i.CandidateScreening.CandidateName.ToLower().Contains(searchText) ||
                    i.CandidateScreening.EmailId.ToLower().Contains(searchText) ||
                    i.CandidateScreening.ContactNumber.ToLower().Contains(searchText));
            }

            return await query
                .OrderByDescending(i => i.ScheduledDate)
                .ToListAsync(ct);
        }




        public async Task<bool> UpdateFeedbackAndStatusAsync(
         int interviewId,
         string feedback,
         int statusId,
         int loggedInUserId,
         CancellationToken ct = default)
        {
            var interview = await _dbContext.Interviews
                .FirstOrDefaultAsync(i => i.InterviewId == interviewId, ct);

            if (interview == null)
                return false;

            interview.Feedback = feedback;
            interview.StatusId = statusId;  
            interview.FeedbackBy = loggedInUserId;
            interview.EditedBy = loggedInUserId;
            interview.IsInterviewComplete= true;
            interview.UpdatedAt = DateTime.UtcNow;

            _dbContext.Interviews.Update(interview);
            await _dbContext.SaveChangesAsync(ct);

            return true;
        }

        public async Task<(string CandidateName, string Email)> GetCandidateEmailAsync(int candidateId, CancellationToken ct = default)
        {
            return await _dbContext.CandidateScreenings
                .Where(c => c.CandidateId == candidateId)
                .Select(c => new ValueTuple<string, string>(c.CandidateName, c.EmailId))
                .FirstOrDefaultAsync(ct);
        }
        public async Task<(string UserName, string Email)> GetUserEmailAsync(int userId, CancellationToken ct = default)
        {
            return await _dbContext.Users
                .Where(u => u.UserId == userId)
                .Select(u => new ValueTuple<string, string>(u.UserName, u.Email))
                .FirstOrDefaultAsync(ct);
        }
        public async Task<int?> GetCandidateStatusIdAsync(int candidateId, CancellationToken ct)
        {
            return await _dbContext.CandidateScreenings
                .Where(c => c.CandidateId == candidateId && c.IsActive)
                .Select(c => (int?)c.StatusId)
                .FirstOrDefaultAsync(ct);
        }
        public async Task<bool> HasRejectedInterviewAsync(int candidateScreeningId, CancellationToken ct)
        {
            var rejectStatus = await _dbContext.Statuses.FirstOrDefaultAsync(s => s.StatusAction == StatusConstants.Rejected && s.IsActive == true, ct);
            int rejectedStatusId = rejectStatus?.StatusId ?? throw new Exception("Rejected status not found in the system.");
            return await _dbContext.Interviews
                .AnyAsync(i => i.CandidateScreeningId == candidateScreeningId && i.StatusId == rejectedStatusId, ct);
        }

    }
}
