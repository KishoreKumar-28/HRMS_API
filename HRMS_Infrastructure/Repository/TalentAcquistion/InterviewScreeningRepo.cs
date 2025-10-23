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

        public async Task<(IEnumerable<Interview>, int)> GetInterviewListAsync(
            int? interviewId, int? candidateScreeningId, bool? isActive,
            int pageNo, int pageSize, CancellationToken ct = default)
        {
            var query = _dbContext.Interviews
                .Include(i => i.CandidateScreening)
                .Include(i => i.PrimaryInterviewerNavigation)
                .Include(i => i.SecondaryInterviewerNavigation)
                .AsQueryable();

            if (interviewId.HasValue)
                query = query.Where(i => i.InterviewId == interviewId.Value);

            if (candidateScreeningId.HasValue)
                query = query.Where(i => i.CandidateScreeningId == candidateScreeningId.Value);

            if (isActive.HasValue)
                query = query.Where(i => i.IsActive == isActive.Value);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(i => i.CreatedAt)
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


        public async Task UpdateAsync(Interview entity, CancellationToken ct = default)
        {
            _dbContext.Interviews.Update(entity);
            await _dbContext.SaveChangesAsync(ct);
        }
      
        public async Task<List<Interview>> GetInterviewsByInterviewerAsync(
     int loggedInUserId, int? candidateId = null, bool? isActive = true, CancellationToken ct = default)
        {
            var query = _dbContext.Interviews
                .Include(i => i.Status)
                .Include(i => i.CandidateScreening)
                    .ThenInclude(cs => cs.Status)
                .Where(i => i.PrimaryInterviewer == loggedInUserId
                         || i.SecondaryInterviewer == loggedInUserId); 

            if (isActive.HasValue)
                query = query.Where(i => i.IsActive == isActive.Value);

            if (candidateId.HasValue)
                query = query.Where(i => i.CandidateScreeningId == candidateId.Value);

            // Order by scheduled date descending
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

    }
}
