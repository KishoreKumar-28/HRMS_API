using HRMS_Application.Interfaces.AppraisalCycle;
using HRMS_Domain.Models.DTOs.AppraisalCycle;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.AppraisalCycle;
using HRMS_Infrastructure.Interfaces.QuarterMasterRepository;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.AppraisalCycle
{
    public class AppraisalCycleService : IAppraisalCycleService
    {
        private readonly IAppraisalCycleRepository _cycleRepo;
        private readonly IQuarterMasterRepository _quarterRepo;

        public AppraisalCycleService(
            IAppraisalCycleRepository cycleRepo,
            IQuarterMasterRepository quarterRepo)
        {
            _cycleRepo = cycleRepo;
            _quarterRepo = quarterRepo;
        }

        public async Task CreateAppraisalCycleAsync(
    AppraisalCycleCreateDto dto,
    int adminUserId,
    Guid companyId,
    CancellationToken ct = default)
        {
            if (dto.CycleStartDate >= dto.CycleEndDate)
                throw new InvalidOperationException(
                    "Cycle start date must be before end date.");

            // Normalize name (spaces, dash, month text)
            var normalizedName = NormalizeCycleName(dto.CycleName);

            // Extract FY + month range from name
            var cycleInfo = ExtractCycleInfo(normalizedName);

            // Validate exact dates based on name
            ValidateDatesAgainstName(
                cycleInfo,
                dto.CycleStartDate,
                dto.CycleEndDate);
           
            bool fyExists = await _cycleRepo.FinancialYearExistsAsync(
                companyId,
                cycleInfo.StartYear,
                cycleInfo.EndYear,
                excludeCycleId: null,
                ct);

            if (fyExists)
                throw new InvalidOperationException(
                    $"An appraisal cycle already exists for FY {cycleInfo.StartYear}-{cycleInfo.EndYear}.");

            var cycle = new AppraisalCycleMaster
            {
                CompanyId = companyId,
                CycleName = normalizedName,
                CycleStartDate = dto.CycleStartDate,
                CycleEndDate = dto.CycleEndDate,
                IsActive = true,
                CreatedBy = adminUserId,
                CreatedAt = DateTime.UtcNow
            };

            await _cycleRepo.AddCycleAsync(cycle, ct);

            var quarters = BuildQuartersForCycle(cycle, adminUserId);
            await _quarterRepo.AddQuartersAsync(quarters, ct);
        }


        private static string NormalizeCycleName(string name)
        {
            name = name
                .Replace("–", "-")
                .Replace("—", "-");

            name = System.Text.RegularExpressions.Regex.Replace(name, @"\s+", " ");
            name = System.Text.RegularExpressions.Regex.Replace(name, @"\s*\(\s*", "(");
            name = System.Text.RegularExpressions.Regex.Replace(name, @"\s*\)\s*", ")");
            name = System.Text.RegularExpressions.Regex.Replace(name, @"\s*-\s*", "-");

            var monthMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "January", "Jan" }, { "February", "Feb" }, { "March", "Mar" },
                { "April", "Apr" }, { "June", "Jun" }, { "July", "Jul" },
                { "August", "Aug" }, { "September", "Sep" },
                { "October", "Oct" }, { "November", "Nov" }, { "December", "Dec" }
            };

            foreach (var m in monthMap)
                name = name.Replace(m.Key, m.Value, StringComparison.OrdinalIgnoreCase);

            return name.Trim();
        }

        private sealed class CycleInfo
        {
            public int StartYear { get; set; }
            public int EndYear { get; set; }
            public int StartMonth { get; set; }
            public int EndMonth { get; set; }
        }


        private static CycleInfo ExtractCycleInfo(string name)
        {
            var fyMatch = System.Text.RegularExpressions.Regex.Match(
                name, @"(\d{4})-(\d{4})");

            if (!fyMatch.Success)
                throw new InvalidOperationException(
                    "Cycle name must contain a valid financial year.");

            var periodMatch = System.Text.RegularExpressions.Regex.Match(
                name, @"\((\w{3})-(\w{3})\)");

            if (!periodMatch.Success)
                throw new InvalidOperationException(
                    "Cycle name must contain a valid month range (e.g., Apr-Mar).");

            return new CycleInfo
            {
                StartYear = int.Parse(fyMatch.Groups[1].Value),
                EndYear = int.Parse(fyMatch.Groups[2].Value),
                StartMonth = MonthToNumber(periodMatch.Groups[1].Value),
                EndMonth = MonthToNumber(periodMatch.Groups[2].Value)
            };
        }

        private static int MonthToNumber(string month)
        {
            return month.ToLower() switch
            {
                "jan" => 1,
                "feb" => 2,
                "mar" => 3,
                "apr" => 4,
                "may" => 5,
                "jun" => 6,
                "jul" => 7,
                "aug" => 8,
                "sep" => 9,
                "oct" => 10,
                "nov" => 11,
                "dec" => 12,
                _ => throw new InvalidOperationException($"Invalid month '{month}'.")
            };
        }


        private static void ValidateDatesAgainstName(
    CycleInfo info,
    DateOnly startDate,
    DateOnly endDate)
        {
            if (info.EndYear != info.StartYear + 1)
                throw new InvalidOperationException(
                    "Financial year must span exactly one year.");

            if (startDate != new DateOnly(info.StartYear, info.StartMonth, 1))
                throw new InvalidOperationException(
                    $"Cycle must start on 01-{info.StartMonth:D2}-{info.StartYear}.");

            int endDay = DateTime.DaysInMonth(info.EndYear, info.EndMonth);

            if (endDate != new DateOnly(info.EndYear, info.EndMonth, endDay))
                throw new InvalidOperationException(
                    $"Cycle must end on {endDay}-{info.EndMonth:D2}-{info.EndYear}.");
        }


        private List<QuarterMaster> BuildQuartersForCycle(
            AppraisalCycleMaster cycle,
            int createdBy)
        {
            var quarters = new List<QuarterMaster>();

            // Convert DateOnly to DateTime for calculation
            var startDate = cycle.CycleStartDate.ToDateTime(TimeOnly.MinValue);
            var currentStart = startDate;

            for (int i = 1; i <= 4; i++)
            {
                // Logic: 3 months per quarter
                var quarterStart = currentStart;
                var quarterEnd = currentStart.AddMonths(3).AddDays(-1);

                quarters.Add(new QuarterMaster
                {
                    Title = $"Q{i}",
                    FromMonth = quarterStart.ToString("MMM"),
                    EndMonth = quarterEnd.ToString("MMM"),
                    CompanyId = cycle.CompanyId,
                    CycleId = cycle.CycleId,
                    IsActive = true,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow
                });

                currentStart = currentStart.AddMonths(3);
            }

            return quarters;
        }

        public async Task<PagedResult<AppraisalCycleGetDto>> GetCyclesAsync(
    int? cycleId,
    string? search,
    int? year,
    int pageNo,
    int pageSize,
    Guid companyId,
    CancellationToken ct)
        {
            if (pageNo <= 0 || pageSize <= 0)
                throw new InvalidOperationException(
                    "PageNo and PageSize must be greater than zero.");

            var (cycles, totalCount) =
                await _cycleRepo.GetCyclesAsync(
                    companyId,
                    cycleId,
                    search,
                    year,
                    pageNo,
                    pageSize,
                    ct);

            var items = cycles.Select(c => new AppraisalCycleGetDto
            {
                CycleId = c.CycleId,
                CycleName = c.CycleName,
                CycleStartDate = c.CycleStartDate,
                CycleEndDate = c.CycleEndDate,
                Quarters = c.QuarterMasters
                    .OrderBy(q => q.Qid)
                    .Select(q => new QuarterGetDto
                    {
                        Qid = q.Qid,
                        Title = q.Title,
                        FromMonth = q.FromMonth,
                        EndMonth = q.EndMonth
                    }).ToList()
            }).ToList();

            return new PagedResult<AppraisalCycleGetDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }



        public async Task UpdateCycleNameAsync(
            AppraisalCycleUpdateDto dto,
            int adminUserId,
            CancellationToken ct)
        {
            var cycle = await _cycleRepo.GetCycleByIdAsync(dto.CycleId, ct)
                ?? throw new KeyNotFoundException("Appraisal cycle not found.");

            if (cycle.CompanyId != dto.CompanyId)
                throw new UnauthorizedAccessException(
                    "CompanyId does not match the appraisal cycle.");

            // Apply updates
            if (!string.IsNullOrWhiteSpace(dto.CycleName))
                cycle.CycleName = NormalizeCycleName(dto.CycleName);

            if (dto.CycleStartDate.HasValue)
                cycle.CycleStartDate = dto.CycleStartDate.Value;

            if (dto.CycleEndDate.HasValue)
                cycle.CycleEndDate = dto.CycleEndDate.Value;

            if (cycle.CycleStartDate >= cycle.CycleEndDate)
                throw new InvalidOperationException(
                    "Cycle start date must be before end date.");

            // Extract info again
            var cycleInfo = ExtractCycleInfo(cycle.CycleName);

            // Validate dates
            ValidateDatesAgainstName(
                cycleInfo,
                cycle.CycleStartDate,
                cycle.CycleEndDate);

            // Block duplicate FY (excluding this cycle)
            bool fyExists = await _cycleRepo.FinancialYearExistsAsync(
                cycle.CompanyId,
                cycleInfo.StartYear,
                cycleInfo.EndYear,
                excludeCycleId: cycle.CycleId,
                ct);

            if (fyExists)
                throw new InvalidOperationException(
                    $"An appraisal cycle already exists for FY {cycleInfo.StartYear}-{cycleInfo.EndYear}.");

            cycle.EditedBy = adminUserId;
            cycle.EditedAt = DateTime.UtcNow;

            await _cycleRepo.UpdateCycleAsync(cycle, ct);
        }

    }
}
