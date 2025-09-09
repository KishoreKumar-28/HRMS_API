using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendancePunchService : IAttendancePunchService
    {
        private readonly IAttendancePunchRepository _repo;
        private const string ModeWeb = "WEB_PORTAL";
        private const string PTCheckIn = "CHECK_IN";
        private const string PTCheckOut = "CHECK_OUT";
        private const string PTBreakOut = "BREAK_OUT";
        private const string PTBreakIn = "BREAK_IN";

        public AttendancePunchService(IAttendancePunchRepository repo) => _repo = repo;

        public Task<PunchResultDto> CheckInAsync(int uid, PunchRequestDto dto, CancellationToken ct) => PunchAndProcessAsync(uid, PTCheckIn, dto, ct);
        public Task<PunchResultDto> BreakOutAsync(int uid, PunchRequestDto dto, CancellationToken ct) => PunchAndProcessAsync(uid, PTBreakOut, dto, ct);
        public Task<PunchResultDto> BreakInAsync(int uid, PunchRequestDto dto, CancellationToken ct) => PunchAndProcessAsync(uid, PTBreakIn, dto, ct);
        public Task<PunchResultDto> CheckOutAsync(int uid, PunchRequestDto dto, CancellationToken ct) => PunchAndProcessAsync(uid, PTCheckOut, dto, ct);

        public async Task<IReadOnlyList<PunchOutDto>> GetMyDayTimelineAsync(int uid, DateOnly date, CancellationToken ct)
        {
            var punches = await _repo.ListDayPunchesAsync(uid, date, ct);
            return punches.Select(p => new PunchOutDto(
                p.PunchId, p.UserId, p.PunchDateTime,
                p.PunchType!.PunchTypeCode, p.PunchMode!.PunchModeCode
            )).ToList();
        }

        // ---- helpers ----

        private async Task<PunchResultDto> PunchAndProcessAsync(int uid, string punchTypeCode, PunchRequestDto dto, CancellationToken ct)
        {
            var nowUtc = DateTime.UtcNow;
            var today = DateOnly.FromDateTime(nowUtc);

            await ValidateFlowAsync(uid, punchTypeCode, today, ct);

            var typeId = await _repo.GetPunchTypeIdByCodeAsync(punchTypeCode, ct);
            var modeId = await _repo.GetPunchModeIdByCodeAsync(ModeWeb, ct);

            var entity = new AttendancePunch
            {
                UserId = uid,
                PunchDate = today,
                PunchDateTime = nowUtc,
                PunchTypeId = typeId,
                PunchModeId = modeId,
                LocationId = dto.LocationId,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Ipaddress = string.IsNullOrWhiteSpace(dto.IpAddress) ? null : IPAddress.Parse(dto.IpAddress),
                IsProcessed = false,
                IsActive = true,
                CreatedBy = uid
            };

            entity = await _repo.InsertPunchAsync(entity, ct);

            var summary = await RecomputeDailyAsync(uid, today, ct);

            return new PunchResultDto(
                new PunchOutDto(entity.PunchId, entity.UserId, entity.PunchDateTime, punchTypeCode, ModeWeb),
                summary
            );
        }

        private async Task ValidateFlowAsync(int uid, string typeCode, DateOnly date, CancellationToken ct)
        {
            var punches = await _repo.ListDayPunchesAsync(uid, date, ct);

            bool hasIn = punches.Any(x => x.PunchType!.PunchTypeCode == PTCheckIn);
            bool hasOut = punches.Any(x => x.PunchType!.PunchTypeCode == PTCheckOut);
            bool openBreak = IsOpenBreak(punches);

            switch (typeCode)
            {
                case PTCheckIn:
                    if (hasIn && !hasOut) throw new InvalidOperationException("Already checked in. Check out before another check-in.");
                    break;
                case PTBreakOut:
                    if (!hasIn) throw new InvalidOperationException("Break out not allowed before check-in.");
                    if (openBreak) throw new InvalidOperationException("Break already open. Do break-in first.");
                    break;
                case PTBreakIn:
                    if (!openBreak) throw new InvalidOperationException("No open break to close.");
                    break;
                case PTCheckOut:
                    if (!hasIn) throw new InvalidOperationException("Check-out not allowed before check-in.");
                    if (hasOut) throw new InvalidOperationException("Already checked out.");
                    if (openBreak) throw new InvalidOperationException("Close the open break before check-out.");
                    break;
            }
        }

        private static bool IsOpenBreak(IEnumerable<AttendancePunch> punches)
        {
            var outs = punches.Count(p => p.PunchType!.PunchTypeCode == PTBreakOut);
            var ins = punches.Count(p => p.PunchType!.PunchTypeCode == PTBreakIn);
            return outs > ins;
        }

        private async Task<DailySummaryDto> RecomputeDailyAsync(int uid, DateOnly date, CancellationToken ct)
        {
            var punches = await _repo.ListDayPunchesAsync(uid, date, ct);

            DateTime? checkIn = punches.Where(p => p.PunchType!.PunchTypeCode == PTCheckIn)
                                       .OrderBy(p => p.PunchDateTime).Select(p => (DateTime?)p.PunchDateTime).FirstOrDefault();
            DateTime? checkOut = punches.Where(p => p.PunchType!.PunchTypeCode == PTCheckOut)
                                       .OrderByDescending(p => p.PunchDateTime).Select(p => (DateTime?)p.PunchDateTime).FirstOrDefault();

            // Pair BREAK_OUT -> BREAK_IN
            var breakPairs = new List<(DateTime start, DateTime end)>();
            DateTime? open = null;
            foreach (var p in punches.OrderBy(p => p.PunchDateTime))
            {
                var code = p.PunchType!.PunchTypeCode;
                if (code == PTBreakOut && open is null) open = p.PunchDateTime;
                else if (code == PTBreakIn && open is not null) { breakPairs.Add((open.Value, p.PunchDateTime)); open = null; }
            }
            var breakHours = Math.Round((decimal)breakPairs.Sum(b => (b.end - b.start).TotalMinutes) / 60m, 2);

            decimal? totalHours = null;
            decimal? workingHours = null;
            if (checkIn.HasValue && checkOut.HasValue && checkOut > checkIn)
            {
                totalHours = Math.Round((decimal)(checkOut.Value - checkIn.Value).TotalHours, 2);
                workingHours = Math.Round(totalHours.Value - breakHours, 2);
            }

            var statusId = (checkIn.HasValue && checkOut.HasValue) ? 1 /* PRESENT */ : 2 /* ABSENT */;

            var daily = await _repo.GetDailyAsync(uid, date, ct) ?? new DailyAttendance
            {
                UserId = uid,
                AttendanceDate = date,
                CreatedBy = uid
            };

            daily.CheckInTime = checkIn;
            daily.CheckOutTime = checkOut;
            daily.TotalHours = totalHours;
            daily.WorkingHours = workingHours;
            daily.BreakHours = breakHours;
            daily.AttendanceStatusId = statusId;

            await _repo.UpsertDailyAsync(daily, ct);

            return new DailySummaryDto(date, daily.CheckInTime, daily.CheckOutTime, daily.TotalHours, daily.WorkingHours, daily.BreakHours, daily.AttendanceStatusId);
        }
    }
}
