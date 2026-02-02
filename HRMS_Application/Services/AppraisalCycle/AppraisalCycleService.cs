using HRMS_Application.Interfaces.AppraisalCycle;
using HRMS_Domain.Models.DTOs.AppraisalCycle;
using HRMS_Domain.Models.Entity;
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
                throw new InvalidOperationException("Cycle start date must be before end date.");

            ValidateCycleNameWithDates(
                dto.CycleName,
                dto.CycleStartDate,
                dto.CycleEndDate);

            var totalMonths =
                ((dto.CycleEndDate.Year - dto.CycleStartDate.Year) * 12)
                + dto.CycleEndDate.Month
                - dto.CycleStartDate.Month + 1;

            if (totalMonths != 12)
                throw new InvalidOperationException(
                    "Invalid appraisal cycle. Only full financial year cycles (12 months) are allowed.");

            var nameExists = await _cycleRepo.CycleNameExistsAsync(
                companyId,
                dto.CycleName.Trim(),
                ct);

            if (nameExists)
                throw new InvalidOperationException(
                    "Cycle name already exists. Please enter a unique cycle name.");            

            var cycle = new AppraisalCycleMaster
            {
                CompanyId = companyId,
                CycleName = dto.CycleName,
                CycleStartDate = dto.CycleStartDate,
                CycleEndDate = dto.CycleEndDate,
                IsActive = true,
                CreatedBy = adminUserId,
                CreatedAt = DateTime.UtcNow
            };

            // 1. Save Cycle
            await _cycleRepo.AddCycleAsync(cycle, ct);

            // 2. Generate Quarters Dynamically
            var quarters = BuildQuartersForCycle(cycle, adminUserId);

            // 3. Save Quarters
            await _quarterRepo.AddQuartersAsync(quarters, ct);
        }

        private static void ValidateCycleNameWithDates(
            string cycleName,
            DateOnly startDate,
            DateOnly endDate)
        {
            // Extract years from cycle name 
            var match = System.Text.RegularExpressions.Regex.Match(
                cycleName,
                @"(\d{4})\s*-\s*(\d{4})");

            if (!match.Success)
                throw new InvalidOperationException(
                    "Cycle name must contain a valid year range (e.g., AY 2025-2026).");

            int nameStartYear = int.Parse(match.Groups[1].Value);
            int nameEndYear = int.Parse(match.Groups[2].Value);

            if (startDate.Year != nameStartYear || endDate.Year != nameEndYear)
            {
                throw new InvalidOperationException(
                    $"Cycle name year range ({nameStartYear}-{nameEndYear}) " +
                    $"does not match the selected date range " +
                    $"({startDate.Year}-{endDate.Year}).");
            }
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

        public async Task<List<AppraisalCycleGetDto>> GetCyclesAsync(
            int? cycleId,
            int userId,
            Guid companyId,
            CancellationToken ct)
        {
            // If cycleId is provided, get specific cycle
            if (cycleId.HasValue)
            {
                var cycle = await _cycleRepo.GetCycleByIdWithQuartersAsync(cycleId.Value, companyId, ct);
                
                if (cycle == null)
                    return new List<AppraisalCycleGetDto>(); // Return empty list if not found

                return new List<AppraisalCycleGetDto>
                {
                    new AppraisalCycleGetDto
                    {
                        CycleId = cycle.CycleId,
                        CycleName = cycle.CycleName,
                        CycleStartDate = cycle.CycleStartDate,
                        CycleEndDate = cycle.CycleEndDate,
                        Quarters = cycle.QuarterMasters
                            .OrderBy(q => q.Qid)
                            .Select(q => new QuarterGetDto
                            {
                                Qid = q.Qid,
                                Title = q.Title,
                                FromMonth = q.FromMonth,
                                EndMonth = q.EndMonth
                            }).ToList()
                    }
                };
            }

            // Get all cycles for the company
            // TODO: In future, add userId-based filtering for admin permissions
            var cycles = await _cycleRepo.GetCyclesWithQuartersAsync(companyId, ct);

            return cycles.Select(c => new AppraisalCycleGetDto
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
        }

        public async Task UpdateCycleNameAsync(
            AppraisalCycleUpdateDto dto,
            int adminUserId,
            CancellationToken ct)
        {
            var cycle = await _cycleRepo.GetCycleByIdAsync(dto.CycleId, ct)
                ?? throw new KeyNotFoundException("Appraisal cycle not found.");

            // Security check: ensure cycle belongs to the company
            if (cycle.CompanyId != dto.CompanyId)
                throw new UnauthorizedAccessException("CompanyId does not match the appraisal cycle.");

            // Update only the fields that are provided
            if (!string.IsNullOrWhiteSpace(dto.CycleName))
                cycle.CycleName = dto.CycleName;

            if (dto.CycleStartDate.HasValue)
                cycle.CycleStartDate = dto.CycleStartDate.Value;

            if (dto.CycleEndDate.HasValue)
                cycle.CycleEndDate = dto.CycleEndDate.Value;

            // Validate that start date is before end date if both are set
            if (cycle.CycleStartDate >= cycle.CycleEndDate)
                throw new InvalidOperationException("Cycle start date must be before end date.");

            cycle.EditedBy = adminUserId;
            cycle.EditedAt = DateTime.UtcNow;

            await _cycleRepo.UpdateCycleAsync(cycle, ct);
        }
    }
}
