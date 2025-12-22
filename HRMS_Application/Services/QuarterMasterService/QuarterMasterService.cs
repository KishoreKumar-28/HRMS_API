using HRMS_Application.Interfaces.QuarterMasterService;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.QuarterMaster;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.QuarterMasterRepository;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.QuarterMasterService
{
    public class QuarterMasterService : IQuarterMasterService
    {
        private readonly IQuarterMasterRepository _repository;
        private readonly IAuditRepository _audit;
        public QuarterMasterService(IQuarterMasterRepository repository, IAuditRepository audit)
        {
            _repository = repository;
            _audit = audit;
        }

        public async Task AddQuarter(QuarterMasterDto dto, int userId, Guid companyId, CancellationToken cancellationToken = default)
        {
            if (companyId == Guid.Empty || string.IsNullOrWhiteSpace(dto.Title))
                throw new ArgumentException("Invalid quarter data.");

            bool exists = await _repository.QuarterExists(dto.Title, companyId, cancellationToken);
            if (exists) throw new InvalidOperationException($"Quarter '{dto.Title}' already exists for this company.");

            var quarter = new QuarterMaster
            {
                CompanyId = companyId,
                Title = dto.Title,
                FromMonth = dto.FromMonth.Trim(),
                EndMonth = dto.EndMonth.Trim(),
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
            };

            var audit = await _audit.AddAsync(TableConstants.QuarterMaster, dto.Qid.ToString(), null, quarter, "Quarter updated", userId);

            //quarter.ReasonId = audit;

            await _repository.AddQuarter(quarter, userId, companyId);
        }

        public async Task DeleteQuarter(int qId, int userId, Guid companyId, CancellationToken cancellationToken = default)
        {
            var quarter = await _repository.GetQuarterById(qId, cancellationToken);
            if (quarter == null) throw new KeyNotFoundException($"Quarter with ID {qId} not found.");

            quarter.IsActive = false;
            quarter.EditedBy = userId;
            quarter.EditedAt = DateTime.UtcNow;

            await _audit.AddAsync(TableConstants.QuarterMaster, qId.ToString(), quarter, quarter, "Quarter marked inactive", userId);

            await _repository.DeleteQuarter(quarter, userId, companyId);

        }

        public async Task UpdateQuarter(QuarterMasterDto dto, int userId, Guid companyId, CancellationToken cancellationToken = default)
        {
            var existing = await _repository.GetQuarterById(dto.Qid.Value, cancellationToken);
            if (existing == null) throw new KeyNotFoundException("Quarter not found.");

            existing.Title = dto.Title.Trim();
            existing.CompanyId = companyId;
            existing.FromMonth = dto.FromMonth.Trim();
            existing.EndMonth = dto.EndMonth.Trim();
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;

            await _audit.AddAsync(TableConstants.QuarterMaster, dto.Qid.ToString(), existing, dto, "Quarter updated", userId);

            await _repository.UpdateQuarter(existing, userId, companyId);
        }

        public async Task<PagedResult<QuarterMasterGetDto>> GetQuarters(Guid? companyId = null, int? qId = null, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var (quarters, totalCount) = await _repository.GetQuarters(companyId, qId, pageNo, pageSize, cancellationToken);

            var items = quarters.Select(q => new QuarterMasterGetDto
            {
                Qid = q.Qid,
                Title = q.Title,
                FromMonth = q.FromMonth,
                EndMonth = q.EndMonth,
                CompanyId = q.CompanyId,
                CompanyName = q.Company?.Name,
                CreatedAt = q.CreatedAt,
                EditedAt = q.EditedAt,
                CreatedByName = q.CreatedByNavigation?.UserName,
                EditedByName = q.EditedByNavigation?.UserName,
                IsActive = q.IsActive
            });

            return new PagedResult<QuarterMasterGetDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };

        }

        public async Task<IEnumerable<GoalDropdownDto>> GetGoalsDropdownAsync(
            Guid companyId,
            int? qId,
            CancellationToken ct = default)
        {
            var (quarters, _) = await _repository.GetQuarters(
             companyId: companyId,
             qId: qId,
             pageNo: 1,
             pageSize: int.MaxValue,
             cancellationToken: ct);

            return quarters
                .OrderBy(q => q.Qid)
                .Select(q =>
                {
                    int fromMonthNo = GetMonthNumber(q.FromMonth);
                    var (startYear, endYear) = ResolveQuarterYearByOrder(fromMonthNo);
                    
                    return new GoalDropdownDto
                    {
                        Qid = q.Qid,
                        YearRange = startYear.ToString(),
                        GoalTitle =
                        $"{q.Title} Goal [{q.FromMonth} {startYear} - {q.EndMonth} {endYear}]"
                    };
                }).ToList();
        }

        public async Task<IEnumerable<ReviewDropdownDto>> GetReviewsDropdownAsync(
        Guid companyId,
        int? qId,
        CancellationToken ct = default)
        {
            var (quarters, _) = await _repository.GetQuarters(
            companyId: companyId,
            qId: qId,
            pageNo: 1,
            pageSize: int.MaxValue,
            cancellationToken: ct);

            int year = DateTime.UtcNow.Year;
            string yearRange = year.ToString();

            return quarters
                .OrderBy(q => q.Qid)
                .Select(q =>
                {
                    int fromMonthNo = GetMonthNumber(q.FromMonth);
                    var (startYear, endYear) = ResolveQuarterYearByOrder(fromMonthNo);
                    
                    return new ReviewDropdownDto
                    {
                        Qid = q.Qid,
                        YearRange = startYear.ToString(),
                        ReviewTitle =
                        $"{q.Title} Review [{q.FromMonth} {startYear} - {q.EndMonth} {endYear}]"
                    };
                }).ToList();
        }

        private static int GetMonthNumber(string month)
        {
            return DateTime.ParseExact(month, "MMM", CultureInfo.InvariantCulture).Month;
        }

        private static (int startYear, int endYear) ResolveQuarterYearByOrder(int fromMonth)
        {
            int currentYear = DateTime.UtcNow.Year;

            // Jul–Dec = current year
            if (fromMonth >= 7)
                return (currentYear, currentYear);

            // Jan–Jun = next year
            return (currentYear + 1, currentYear + 1);
        }


    }
}
