using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Attendance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Attendance
{
    public sealed class AttendancePunchService : IAttendancePunchService
    {
        private readonly IAttendancePunchRepository _repo;
        private const string MODE_WEB = "WEB_PORTAL";
        private const string PT_CHECKIN = "CHECK_IN";
        private const string PT_CHECKOUT = "CHECK_OUT";
        private const string PT_BREAKOUT = "BREAK_OUT";
        private const string PT_BREAKIN = "BREAK_IN";

        public AttendancePunchService(IAttendancePunchRepository repo) => _repo = repo;

        public Task<PunchResultDto> CheckInAsync(int currentUserId, PunchRequestDto dto, CancellationToken ct = default)
            => PunchAndProcessAsync(currentUserId, PT_CHECKIN, dto, ct);

        public Task<PunchResultDto> BreakOutAsync(int currentUserId, PunchRequestDto dto, CancellationToken ct = default)
            => PunchAndProcessAsync(currentUserId, PT_BREAKOUT, dto, ct);

        public Task<PunchResultDto> BreakInAsync(int currentUserId, PunchRequestDto dto, CancellationToken ct = default)
            => PunchAndProcessAsync(currentUserId, PT_BREAKIN, dto, ct);

        public Task<PunchResultDto> CheckOutAsync(int currentUserId, PunchRequestDto dto, CancellationToken ct = default)
            => PunchAndProcessAsync(currentUserId, PT_CHECKOUT, dto, ct);

        public async Task<IReadOnlyList<PunchOutDto>> GetMyDayTimelineAsync(
            int currentUserId,
            DateOnly attendanceDate,
            CancellationToken ct = default)
        {
            var punches = await _repo.ListDayPunchesAsync(currentUserId, attendanceDate, ct);

            return punches.Select(p => new PunchOutDto(
                p.PunchId,
                p.UserId,
                p.PunchDateTime,
                p.PunchType?.PunchTypeCode ?? string.Empty,
                p.PunchMode?.PunchModeCode ?? string.Empty
            )).ToList();
        }
        // ---- Helpers ----

        private async Task<PunchResultDto> PunchAndProcessAsync(
            int currentUserId, string punchTypeCode, PunchRequestDto dto, CancellationToken ct)
        {
            var nowUtc = DateTime.UtcNow;
            var today = DateOnly.FromDateTime(nowUtc);

            var typeId = await _repo.GetPunchTypeIdByCodeAsync(punchTypeCode, ct);
            var modeId = await _repo.GetPunchModeIdByCodeAsync("WEB_PORTAL", ct);

            await ValidateFlowAsync(currentUserId, punchTypeCode, today, ct);

            var punch = new AttendancePunches
            {
                UserId = currentUserId,
                PunchDateTime = nowUtc,                  // precise time
                PunchDate = today,                   // DateOnly for date column
                PunchTypeId = typeId,
                PunchModeId = modeId,
                LocationId = dto.LocationId,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Ipaddress = dto.IpAddress,
                IsValidPunch = true,
                IsProcessed = false
            };

            punch = await _repo.InsertPunchAsync(punch, ct);

            var summary = await RecomputeDailyAsync(currentUserId, today, ct);

            var outDto = new PunchOutDto(
                punch.PunchId, punch.UserId, punch.PunchDateTime, punchTypeCode, "WEB_PORTAL"
            );

            return new PunchResultDto(outDto, summary);
        }

        private async Task ValidateFlowAsync(int userId, string punchTypeCode, DateOnly attendanceDate, CancellationToken ct)
        {
            var punches = await _repo.ListDayPunchesAsync(userId, attendanceDate, ct);

            bool hasCheckIn = punches.Any(p => p.PunchType?.PunchTypeCode == PT_CHECKIN);
            bool hasCheckOut = punches.Any(p => p.PunchType?.PunchTypeCode == PT_CHECKOUT);
            bool openBreak = IsOpenBreak(punches);

            switch (punchTypeCode)
            {
                case PT_CHECKIN:
                    if (hasCheckIn && !hasCheckOut)
                        throw new InvalidOperationException("Cannot Check-In again before Check-Out.");
                    break;

                case PT_BREAKOUT:
                    if (!hasCheckIn)
                        throw new InvalidOperationException("Break Out not allowed before Check-In.");
                    if (openBreak)
                        throw new InvalidOperationException("A break is already open. Please Break-In first.");
                    break;

                case PT_BREAKIN:
                    if (!openBreak)
                        throw new InvalidOperationException("No open break to close.");
                    break;

                case PT_CHECKOUT:
                    if (!hasCheckIn)
                        throw new InvalidOperationException("Cannot Check-Out before Check-In.");
                    if (openBreak)
                        throw new InvalidOperationException("Cannot Check-Out while a break is open. Please Break-In first.");
                    if (hasCheckOut)
                        throw new InvalidOperationException("Already Checked-Out.");
                    break;
            }
        }

        private static bool IsOpenBreak(List<AttendancePunches> punches)
        {
            // counts of BREAK_OUT and BREAK_IN; if outs > ins => open
            var outs = punches.Count(p => p.PunchType?.PunchTypeCode == PT_BREAKOUT);
            var ins = punches.Count(p => p.PunchType?.PunchTypeCode == PT_BREAKIN);
            return outs > ins;
        }

        private async Task<DailySummaryDto> RecomputeDailyAsync(int userId, DateOnly attendanceDate, CancellationToken ct)
        {
            var punches = await _repo.ListDayPunchesAsync(userId, attendanceDate, ct);

            DateTime? checkIn = punches.Where(p => p.PunchType!.PunchTypeCode == "CHECK_IN")
                                        .OrderBy(p => p.PunchDateTime).Select(p => (DateTime?)p.PunchDateTime)
                                        .FirstOrDefault();

            DateTime? checkOut = punches.Where(p => p.PunchType!.PunchTypeCode == "CHECK_OUT")
                                        .OrderByDescending(p => p.PunchDateTime).Select(p => (DateTime?)p.PunchDateTime)
                                        .FirstOrDefault();

            // Break pairing (BREAK_OUT -> BREAK_IN)
            var breakPairs = new List<(DateTime start, DateTime end)>();
            DateTime? open = null;
            foreach (var p in punches.OrderBy(p => p.PunchDateTime))
            {
                var code = p.PunchType!.PunchTypeCode;
                if (code == "BREAK_OUT" && open is null) open = p.PunchDateTime;
                else if (code == "BREAK_IN" && open is not null)
                {
                    breakPairs.Add((open.Value, p.PunchDateTime));
                    open = null;
                }
            }

            var breakMinutes = breakPairs.Sum(b => (int)(b.end - b.start).TotalMinutes);
            var breakHoursDec = Math.Round((decimal)breakMinutes / 60m, 2);

            decimal? totalHours = null;
            decimal? workingHours = null;

            if (checkIn.HasValue && checkOut.HasValue && checkOut > checkIn)
            {
                totalHours = Math.Round((decimal)(checkOut.Value - checkIn.Value).TotalHours, 2);
                workingHours = Math.Round(totalHours.Value - breakHoursDec, 2);
            }

            var statusId = (checkIn.HasValue && checkOut.HasValue) ? 1 /* PRESENT */ : 2 /* ABSENT */;

            var daily = await _repo.GetDailyAsync(userId, attendanceDate, ct) ?? new DailyAttendance
            {
                UserId = userId,
                AttendanceDate = attendanceDate,
                CreatedBy = userId
            };

            daily.CheckInTime = checkIn;
            daily.CheckOutTime = checkOut;
            daily.TotalHours = totalHours;
            daily.WorkingHours = workingHours;
            daily.BreakHours = breakHoursDec;
            daily.AttendanceStatusId = statusId;
            daily.EditedBy = userId;
            daily.EditedAt = DateTime.UtcNow;

            await _repo.UpsertDailyAsync(daily, ct);

            return new DailySummaryDto(
                attendanceDate, daily.CheckInTime, daily.CheckOutTime,
                daily.TotalHours, daily.WorkingHours, daily.BreakHours, daily.AttendanceStatusId
            );
        }

        private async Task<int> ResolveStatusIdAsync(string statusCode, CancellationToken ct)
        {
            // Avoid new repository just for this: query directly if DbContext is accessible;
            // Here we don't have DbContext, so simplest is to assume PRESENT=1 else fall back to 2 (ABSENT).
            // If you prefer strict DB resolve, move this into repository.
            try
            {
                // fast path: many seeds set PRESENT to 1
                if (statusCode == "PRESENT") return 1;
            }
            catch { /* ignore */ }

            // fallback (ABSENT) matches your default 2
            return 2;
        }
    }
}
