using HRMS_Application.Interfaces.Attendance;
using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.Biometric;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Biometric;
using HRMS_Infrastructure.Interfaces.UserManagement;
using HRMS_Infrastructure.Services.Biometric;
using Microsoft.Extensions.Options;
using System.Net;

namespace HRMS_Application.Services.Attendance
{
    /// <inheritdoc />
    public sealed class AttendancePunchService : IAttendancePunchService
    {
        private readonly IAttendancePunchRepository _repo;
        private readonly IAttendanceLocationRepository _locationRepository;
        private readonly AttendanceRulesOptions _rules;
        private readonly ICompOffService _compOffService;
        private readonly ILeavePolicyService _leavePolicyService;
        private readonly IUserManagement _userManagementService;
        private readonly IBiometricRepository _biometricRepository;

        public AttendancePunchService(
            IAttendancePunchRepository repo,
            IOptions<AttendanceRulesOptions> rules,
            IAttendanceLocationRepository locationRepository,
            ICompOffService compOffService,
            ILeavePolicyService leavePolicyService,
            IUserManagement userManagement,
            IBiometricRepository biometricRepository)
        {
            _repo = repo;
            _rules = rules.Value;
            _locationRepository = locationRepository;
            _compOffService = compOffService;
            _leavePolicyService = leavePolicyService;
            _userManagementService = userManagement;
            _biometricRepository = biometricRepository;
        }

        /// <inheritdoc />
        public Task<PunchResultDto> CheckInAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.CheckInAsync | User={uid}");
            return PunchAndProcessAsync(uid, AttendanceConstants.PTCheckIn, dto, ct);
        }

        /// <inheritdoc />
        public Task<PunchResultDto> BreakOutAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.BreakOutAsync | User={uid}");
            return PunchAndProcessAsync(uid, AttendanceConstants.PTBreakOut, dto, ct);
        }

        /// <inheritdoc />
        public Task<PunchResultDto> BreakInAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.BreakInAsync | User={uid}");
            return PunchAndProcessAsync(uid, AttendanceConstants.PTBreakIn, dto, ct);
        }

        /// <inheritdoc />
        public Task<PunchResultDto> CheckOutAsync(int uid, PunchRequestDto dto, CancellationToken ct)
        {
            AppLogger.Info($"AttendancePunchService.CheckOutAsync | User={uid}");
            return PunchAndProcessAsync(uid, AttendanceConstants.PTCheckOut, dto, ct);
        }

        /// <inheritdoc />
        public async Task<IReadOnlyList<PunchOutDto>> GetMyDayTimelineAsync(int userId, DateOnly d, CancellationToken ct)
        {
            if (userId <= 0)
                throw new UnauthorizedAccessException("Invalid user.");

            AppLogger.Info($"[Timeline] Start | User={userId} Date={d}");

            // get employee and code
            var users = await _userManagementService.GetUserListAsync(userId: userId);
            var emp = users.FirstOrDefault();
            if (emp == null)
            {
                AppLogger.Warn($"[Timeline] Employee not found | User={userId}");
                return Array.Empty<PunchOutDto>();
            }

            var empCode = emp.EmployeeCode;
            if (string.IsNullOrWhiteSpace(empCode))
            {
                AppLogger.Warn($"[Timeline] EmployeeCode missing | User={userId}");
                return Array.Empty<PunchOutDto>();
            }

            // window
            var shift = await _repo.GetAssignedShiftAsync(userId, d, ct);
            bool crossMidnight = shift?.CrossMidnight ?? false;
            var (windowStart, windowEnd) = GetShiftWindow(d, crossMidnight);

            AppLogger.Info($"[TimelineWindow] User={userId} | Start={windowStart} | End={windowEnd}");

            // web punches in window (uses repo helper that returns all user punches then filter)
            var allWeb = await _repo.ListAllPunchesForUserAsync(userId, ct);
            var webPunches = allWeb
                .Where(p => p.PunchDateTime >= windowStart && p.PunchDateTime <= windowEnd)
                .ToList();

            // biometric punches in window
            var bioPunches = await _biometricRepository.GetLogsBetween(empCode, windowStart, windowEnd, ct);

            // merge
            var unified = new List<PunchOutDto>();

            foreach (var p in webPunches)
            {
                unified.Add(new PunchOutDto(
                    p.PunchId,
                    p.UserId,
                    ToUtc(p.PunchDateTime),
                    p.PunchType!.PunchTypeCode,
                    p.PunchMode!.PunchModeCode
                ));
            }

            foreach (var bio in bioPunches)
            {
                var code = string.Equals(bio.Direction, "in", StringComparison.OrdinalIgnoreCase)
                    ? AttendanceConstants.PTCheckIn
                    : AttendanceConstants.PTCheckOut;

                unified.Add(new PunchOutDto(
                    0,
                    userId,
                    ToUtc(bio.LogDate),
                    code,
                    "BIOMETRIC"
                ));
            }

            if (!unified.Any())
            {
                AppLogger.Info($"[Timeline] No punches found | User={userId} | Window={windowStart}->{windowEnd}");
                return Array.Empty<PunchOutDto>();
            }

            // order by timestamp then remove duplicates (same time + same type)
            var ordered = unified
                .OrderBy(x => x.PunchDateTime)
                .GroupBy(x => new { x.PunchDateTime, x.PunchTypeCode })
                .Select(g => g.First())
                .ToList();

            AppLogger.Info($"[Timeline] Final Count={ordered.Count} | User={userId}");
            return ordered;
        }

        /// <inheritdoc />
        public async Task<bool> RecalculateAttendanceAsync(int userId, DateOnly fromDate, DateOnly toDate, CancellationToken ct)
        {
            Guard.Positive(userId, nameof(userId));
            if (fromDate > toDate) throw new ArgumentException("FromDate cannot be later than ToDate.");

            AppLogger.Info($"[Recalc] Starting attendance recalculation | User={userId} | Range={fromDate}→{toDate}");

            // fetch employee code once
            var users = await _userManagementService.GetUserListAsync(userId: userId);
            var emp = users.FirstOrDefault();
            if (emp == null) throw new InvalidOperationException("Employee not found for recalculation.");

            string empCode = emp.EmployeeCode ?? "";

            for (var d = fromDate; d <= toDate; d = d.AddDays(1))
            {
                try
                {
                    var shift = await _repo.GetAssignedShiftAsync(userId, d, ct);
                    bool crossMidnight = shift?.CrossMidnight ?? false;
                    var (windowStart, windowEnd) = GetShiftWindow(d, crossMidnight);

                    // get punches from both sources
                    var allWeb = await _repo.ListAllPunchesForUserAsync(userId, ct);
                    var webPunches = allWeb.Where(p => p.PunchDateTime >= windowStart && p.PunchDateTime <= windowEnd).ToList();

                    var bioPunches = await _biometricRepository.GetLogsBetween(empCode, windowStart, windowEnd, ct);

                    // unify into ordered events
                    var events = MergePunchEvents(webPunches, bioPunches);

                    if (events.Count == 0)
                    {
                        // mark absent
                        var absent = await _repo.GetDailyAsync(userId, d, ct) ?? new DailyAttendance
                        {
                            UserId = userId,
                            AttendanceDate = d,
                            CreatedBy = userId,
                            IsActive = true
                        };
                        var attStatusId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Absent, ct);
                        absent.AttendanceStatusId = attStatusId;
                        absent.TotalHours = 0;
                        absent.WorkingHours = 0;
                        absent.BreakHours = 0;
                        await _repo.UpsertDailyAsync(absent, ct);
                        AppLogger.Info($"[Recalc] Absent | User={userId} | Date={d}");
                        continue;
                    }

                    // determine first IN and last OUT
                    DateTime? firstIn = events.Where(e => e.Type == AttendanceConstants.PTCheckIn).Select(e => e.Timestamp).FirstOrDefault();
                    DateTime? lastOut = events.Where(e => e.Type == AttendanceConstants.PTCheckOut).Select(e => e.Timestamp).LastOrDefault();

                    // If only one punch (treat as check-in only)
                    if (!firstIn.HasValue && events.Any())
                    {
                        // fallback: try to interpret first event as check-in
                        firstIn = events.First().Timestamp;
                    }

                    // compute breaks from OUT->IN pairs (we only treat biometric/web out->in gaps as breaks)
                    var breakPairs = new List<(DateTime start, DateTime end)>();
                    DateTime? openOut = null;
                    foreach (var ev in events)
                    {
                        if (ev.Type == AttendanceConstants.PTCheckOut && openOut is null)
                            openOut = ev.Timestamp;
                        else if (ev.Type == AttendanceConstants.PTCheckIn && openOut is not null)
                        {
                            breakPairs.Add((openOut.Value, ev.Timestamp));
                            openOut = null;
                        }
                    }
                    var breakMinutes = (decimal)breakPairs.Sum(b => (b.end - b.start).TotalMinutes);

                    // working calculation: only if both in & out exist
                    decimal? workingHours = null;
                    decimal? totalHours = null;

                    if (firstIn.HasValue && lastOut.HasValue)
                    {
                        var end = lastOut.Value;
                        if (end < firstIn.Value) // cross-midnight raw times
                            end = end.AddDays(1);

                        var totalMinutes = (decimal)(end - firstIn.Value).TotalMinutes;
                        var workMinutes = totalMinutes - breakMinutes;

                        totalHours = ConvertMinutesToHHmm(totalMinutes);
                        workingHours = ConvertMinutesToHHmm(workMinutes);

                        AppLogger.Info($"[Recalc] IN={firstIn} OUT={lastOut} TotalMin={totalMinutes} BreakMin={breakMinutes} Work(HH.mm)={workingHours}");
                    }

                    // determine status
                    var policyConfig = await _repo.GetPolicyConfigForUserOnDateAsync(userId, d, ct);
                    string statusCode = await DetermineStatusCodeForRecalc(userId, d, shift, firstIn, lastOut, workingHours, ct);

                    var statusId = await _repo.GetStatusIdByCodeAsync(statusCode, ct);
                    var daily = await _repo.GetDailyAsync(userId, d, ct) ?? new DailyAttendance
                    {
                        UserId = userId,
                        AttendanceDate = d,
                        CreatedBy = userId,
                        IsActive = true
                    };

                    daily.CheckInTime = firstIn.HasValue ? ToUtc(firstIn.Value) : null;
                    daily.CheckOutTime = lastOut.HasValue ? ToUtc(lastOut.Value) : null;
                    daily.TotalHours = totalHours;
                    daily.WorkingHours = workingHours;
                    daily.BreakHours = ConvertMinutesToHHmm(breakMinutes);
                    daily.AttendanceStatusId = statusId;
                    daily.IsActive = true;

                    // --- COMPOFF LOGIC (scheduler only) ---
                    try
                    {
                        var isHoliday = await _repo.IsHolidayAsync(userId, d, ct);
                        var isWeeklyOff = await _repo.IsWeeklyOffAsync(userId, d, ct);

                        // Only apply on holiday or weekly off
                        if (isHoliday || isWeeklyOff)
                        {
                            if (daily.WorkingHours is not null && daily.WorkingHours > 0)
                            {
                                // Determine required hours from already-fetched policyConfig
                                var requiredHours = (policyConfig?.MinWorkingHours is decimal mw && mw > 0)
                                    ? mw
                                    : _rules.DefaultRequiredHours;   // fallback

                                AppLogger.Info($"[CompOff][Scheduler] RequiredHours={requiredHours} from policy");

                                // Load leave policy definition (to check comp-off entitlement exists)
                                var leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(
                                    companyId: emp.CompanyId,
                                    branchId: emp.BranchId,
                                    empTypeId: emp.EmpTypeId ?? 0);

                                var compOffPolicy = leavePolicies?
                                    .FirstOrDefault(lp => lp.LeaveShortCode == LeaveConstants.LeaveTypeCodeCompOff);

                                if (compOffPolicy != null)
                                {
                                    if (daily.WorkingHours >= requiredHours)
                                    {
                                        await _compOffService.CreateAsync(
                                            userId,
                                            d,
                                            daily.WorkingHours.Value,
                                            requiredHours,
                                            ct);

                                        AppLogger.Info(
                                            $"[CompOff][Scheduler] Created | User={userId}, Date={d}, Worked={daily.WorkingHours} >= Required={requiredHours}");
                                    }
                                    else
                                    {
                                        AppLogger.Info(
                                            $"[CompOff][Scheduler] Not eligible | Worked={daily.WorkingHours} < Required={requiredHours}");
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"[CompOff][Scheduler] Error: {ex.Message}");
                    }

                    await _repo.UpsertDailyAsync(daily, ct);
                    AppLogger.Info($"[Recalc] Updated | User={userId} | Date={d} | WorkHr={workingHours} | Status={statusCode}");
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[Recalc] Error processing {userId} on {d}: {ex}");
                }
            }

            AppLogger.Info($"[Recalc] Completed attendance recalculation | User={userId}");
            return true;
        }

        /// <inheritdoc />
        // convenience: recalc for day shift users (scheduler)
        public async Task RecalculateAttendanceForDayShiftAsync(DateOnly date, CancellationToken ct)
        {
            var users = await _repo.GetUsersByShiftTypeAsync(crossMidnight: false, date, ct);
            foreach (var uid in users)
            {
                await RecalculateAttendanceAsync(uid, date, date, ct);
            }
        }

        /// <inheritdoc />
        // convenience: recalc for night shift users (scheduler)
        public async Task RecalculateAttendanceForNightShiftAsync(DateOnly date, CancellationToken ct)
        {
            var users = await _repo.GetUsersByShiftTypeAsync(crossMidnight: true, date, ct);
            foreach (var uid in users)
            {
                await RecalculateAttendanceAsync(uid, date, date, ct);
            }
        }

        // ---- helpers ----

        private async Task<PunchResultDto> PunchAndProcessAsync(int uid, string punchTypeCode, PunchRequestDto dto, CancellationToken ct)
        {
            if (uid <= 0) throw new UnauthorizedAccessException("Invalid user.");
            if (dto is null) throw new ArgumentNullException(nameof(dto));

            AppLogger.Info($"PunchAndProcessAsync started | User={uid} Type={punchTypeCode}");

            if (dto.Latitude is not null && (dto.Latitude < -90m || dto.Latitude > 90m))
                throw new ArgumentException("Latitude must be between -90 and 90.");
            if (dto.Longitude is not null && (dto.Longitude < -180m || dto.Longitude > 180m))
                throw new ArgumentException("Longitude must be between -180 and 180.");
            if (!string.IsNullOrWhiteSpace(dto.IpAddress) && !IPAddress.TryParse(dto.IpAddress, out _))
                throw new ArgumentException("IpAddress is invalid.");

            var nowUtc = DateTime.UtcNow;
            var today = DateOnly.FromDateTime(nowUtc);

            // --- Mandatory Latitude/Longitude ---
            if (punchTypeCode == AttendanceConstants.PTCheckIn || punchTypeCode == AttendanceConstants.PTCheckOut)
            {
                if (dto.Latitude is null || dto.Longitude is null)
                    throw new InvalidOperationException("Latitude and Longitude are mandatory for Check-In and Check-Out.");
            }

            // --- Pre-checks: block duplicate checkin if web/biometric already exists ---
            if (punchTypeCode == AttendanceConstants.PTCheckIn)
            {
                var existingWebIn = (await _repo.ListDayPunchesAsync(uid, today, null, null, null, ct))
                    .Any(x => x.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckIn);
                if (existingWebIn)
                    throw new InvalidOperationException("Already checked-in (Web).");

                // biometric check - employee code required
                var users = await _userManagementService.GetUserListAsync(userId: uid);
                var emp = users.FirstOrDefault();
                var empCode = emp?.EmployeeCode;
                if (!string.IsNullOrWhiteSpace(empCode))
                {
                    var hasBio = await _biometricRepository.HasCheckInAsync(empCode, today, ct);
                    if (hasBio)
                        throw new InvalidOperationException("Already checked-in (Biometric).");
                }
            }

            // --- Location and WFH Validation ---
            int? resolvedLocId = null;
            bool isWithinLocation = false;

            if (dto.Latitude.HasValue && dto.Longitude.HasValue)
            {
                var allLocations = await _locationRepository.ListAsync(true, null, ct);
                foreach (var loc in allLocations.Where(l => l.IsGeoFencingEnabled && l.Latitude != null && l.Longitude != null))
                {
                    var distanceMeters = HaversineMeters(
                        (double)dto.Latitude.Value, (double)dto.Longitude.Value,
                        (double)loc.Latitude!.Value, (double)loc.Longitude!.Value);

                    if (distanceMeters <= (double)loc.RadiusMeters)
                    {
                        isWithinLocation = true;
                        resolvedLocId = loc.LocationId;
                        break;
                    }
                }

                if (!isWithinLocation)
                {
                    bool hasWfh = await _repo.HasApprovedWfhAsync(uid, today, ct);
                    if (!hasWfh)
                        throw new InvalidOperationException("You are outside the attendance location. WFH approval required for Check-In/Check-Out.");

                    AppLogger.Info($"WFH approved — outside punch allowed for User={uid} on {today}");
                }
            }
            else
            {
                throw new InvalidOperationException("Geo-coordinates missing for Check-In/Check-Out.");
            }

            // --- Flow validation (sequence rules) ---
            await ValidateFlowAsync(uid, punchTypeCode, today, ct);

            // --- Strict shift checks for checkout (cross-midnight allowed to next day) ---
            if (punchTypeCode == AttendanceConstants.PTCheckOut)
            {
                var shift = await _repo.GetAssignedShiftAsync(uid, today, ct);
                if (shift is not null && shift.CrossMidnight)
                {
                    var todayLocal = DateOnly.FromDateTime(DateTime.UtcNow);
                    if (todayLocal != today && todayLocal != today.AddDays(1))
                        throw new InvalidOperationException("Night shift checkout allowed only on the shift date or next morning.");
                }
                else
                {
                    var todayLocal = DateOnly.FromDateTime(DateTime.UtcNow);
                    if (todayLocal != today)
                        throw new InvalidOperationException("Day shift checkout must happen on the same day.");
                }
            }

            // --- Create punch record (no recompute) ---
            var typeId = await _repo.GetPunchTypeIdByCodeAsync(punchTypeCode, ct);
            var modeId = await _repo.GetPunchModeIdByCodeAsync(AttendanceConstants.ModeWeb, ct);

            var entity = new AttendancePunch
            {
                UserId = uid,
                PunchDate = today,
                PunchDateTime = ToUtc(nowUtc),
                PunchTypeId = typeId,
                PunchModeId = modeId,
                LocationId = resolvedLocId,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                Ipaddress = string.IsNullOrWhiteSpace(dto.IpAddress) ? null : IPAddress.Parse(dto.IpAddress),
                IsProcessed = false,
                IsActive = true,
                CreatedBy = uid
            };

            entity = await _repo.InsertPunchAsync(entity, ct);

            AppLogger.Info($"PunchAndProcessAsync completed | User={uid} PunchId={entity.PunchId}");

            return new PunchResultDto(
                new PunchOutDto(entity.PunchId, entity.UserId, ToUtc(entity.PunchDateTime), punchTypeCode, AttendanceConstants.ModeWeb),
                new DailySummaryDto(DateOnly.FromDateTime(DateTime.UtcNow), null, null, null,null,null,0)
            );
        }

        private async Task ValidateFlowAsync(int uid, string typeCode, DateOnly date, CancellationToken ct)
        {
            var punches = await _repo.ListDayPunchesAsync(uid, date, null, null, null, ct);

            bool hasIn = punches.Any(x => x.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckIn);
            bool hasOut = punches.Any(x => x.PunchType!.PunchTypeCode == AttendanceConstants.PTCheckOut);
            bool openBreak = IsOpenBreak(punches);

            AppLogger.Info($"ValidateFlowAsync | User={uid} Type={typeCode} HasIn={hasIn} HasOut={hasOut} OpenBreak={openBreak}");

            switch (typeCode)
            {
                case AttendanceConstants.PTCheckIn:
                    if (hasIn) throw new InvalidOperationException("Already checked in. Check out before another check-in.");
                    break;
                case AttendanceConstants.PTCheckOut:
                    {
                        if (!hasIn)
                            throw new InvalidOperationException("Check-out not allowed before check-in.");

                        if (openBreak)
                            throw new InvalidOperationException("Close the open break before check-out.");

                        var shift = await _repo.GetAssignedShiftAsync(uid, date, ct);
                        if (shift is not null && shift.CrossMidnight)
                        {
                            var today = DateOnly.FromDateTime(DateTime.UtcNow);
                            if (today != date && today != date.AddDays(1))
                                throw new InvalidOperationException("Night shift checkout must happen on same or next day.");
                        }
                        else
                        {
                            var today = DateOnly.FromDateTime(DateTime.UtcNow);
                            if (today != date)
                                throw new InvalidOperationException("Day shift checkout must happen on the same day.");
                        }

                        break;
                    }
                case AttendanceConstants.PTBreakIn:
                    if (!openBreak) throw new InvalidOperationException("No open break to close.");
                    break;
                case AttendanceConstants.PTBreakOut:
                    if (!hasIn) throw new InvalidOperationException("Break-out not allowed before check-in.");
                    if (hasOut) throw new InvalidOperationException("Already checked out.");
                    if (openBreak) throw new InvalidOperationException("Close the open break before new break-out.");
                    break;
            }
        }

        private static bool IsOpenBreak(IEnumerable<AttendancePunch> punches)
        {
            var outs = punches.Count(p => p.PunchType!.PunchTypeCode == AttendanceConstants.PTBreakOut);
            var ins = punches.Count(p => p.PunchType!.PunchTypeCode == AttendanceConstants.PTBreakIn);
            return outs > ins;
        }

        // --- Helper: Merge events from web + biometric into ordered list
        private List<PunchEvent> MergePunchEvents(List<AttendancePunch> webPunches, List<BiometricPunchDto> bioPunches)
        {
            var list = new List<PunchEvent>();

            foreach (var p in webPunches)
            {
                list.Add(new PunchEvent
                {
                    Timestamp = ToUtc(p.PunchDateTime),
                    Type = p.PunchType!.PunchTypeCode,
                    Source = p.PunchMode!.PunchModeCode
                });
            }

            foreach (var b in bioPunches)
            {
                list.Add(new PunchEvent
                {
                    Timestamp = ToUtc(b.LogDate),
                    Type = string.Equals(b.Direction, "in", StringComparison.OrdinalIgnoreCase) ? AttendanceConstants.PTCheckIn : AttendanceConstants.PTCheckOut,
                    Source = "BIOMETRIC"
                });
            }

            return list.OrderBy(e => e.Timestamp).ToList();
        }

        // Determine shift window for normal vs cross-midnight (noon boundary)
        private (DateTime start, DateTime end) GetShiftWindow(DateOnly d, bool crossMidnight)
        {
            DateTime nowLocal = DateTime.Now;

            if (crossMidnight)
            {
                if (nowLocal.TimeOfDay < new TimeSpan(12, 0, 0))
                {
                    // yesterday 12 PM -> today 12 PM
                    return (d.AddDays(-1).ToDateTime(new TimeOnly(12, 0)), d.ToDateTime(new TimeOnly(12, 0)));
                }
                else
                {
                    // today 12 PM -> tomorrow 12 PM
                    return (d.ToDateTime(new TimeOnly(12, 0)), d.AddDays(1).ToDateTime(new TimeOnly(12, 0)));
                }
            }

            // normal day windows
            return (d.ToDateTime(TimeOnly.MinValue), d.ToDateTime(new TimeOnly(23, 59, 59)));
        }
        public async Task<bool> RecalculateAttendanceForShiftAssignmentAsync(
    int userId,
    List<DateOnly> dates,
    CancellationToken ct)
        {
            Guard.Positive(userId, nameof(userId));
            if (dates == null || dates.Count == 0)
                throw new ArgumentException("Date list cannot be empty.");

            AppLogger.Info($"[RecalcShift] Starting assigned-shift attendance recalculation | User={userId} | Dates={dates.Count}");

            // Fetch employee once
            var users = await _userManagementService.GetUserListAsync(userId: userId);
            var emp = users.FirstOrDefault();
            if (emp == null) throw new InvalidOperationException("Employee not found.");

            string empCode = emp.EmployeeCode??"";

            // Fetch all punches once for performance
            var allWebPunches = await _repo.ListAllPunchesForUserAsync(userId, ct);

            foreach (var d in dates.OrderBy(x => x))
            {
                try
                {
                    AppLogger.Info($"[RecalcShift] Processing | User={userId} Date={d}");

                    // Load shift for this date
                    var shift = await _repo.GetAssignedShiftAsync(userId, d, ct);
                    bool crossMidnight = shift?.CrossMidnight ?? false;

                    // Window logic (12AM or next-day 12PM for cross-midnight)
                    var (windowStart, windowEnd) = GetShiftWindow(d, crossMidnight);

                    // Filter web punches for this date window
                    var webPunches = allWebPunches
                        .Where(p => p.PunchDateTime >= windowStart && p.PunchDateTime <= windowEnd)
                        .ToList();

                    // Load biometric logs
                    var bioPunches = await _biometricRepository.GetLogsBetween(empCode, windowStart, windowEnd, ct);

                    // Merge and order
                    var events = MergePunchEvents(webPunches, bioPunches);

                    // ABSENT case
                    if (events.Count == 0)
                    {
                        var absent = await _repo.GetDailyAsync(userId, d, ct) ?? new DailyAttendance
                        {
                            UserId = userId,
                            AttendanceDate = d,
                            CreatedBy = userId,
                            IsActive = true
                        };

                        var absentStatusId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Absent, ct);
                        absent.AttendanceStatusId = absentStatusId;
                        absent.TotalHours = 0;
                        absent.WorkingHours = 0;
                        absent.BreakHours = 0;
                        await _repo.UpsertDailyAsync(absent, ct);

                        AppLogger.Info($"[RecalcShift] Absent | User={userId} | Date={d}");
                        continue;
                    }

                    // Determine first IN + last OUT
                    DateTime? firstIn = events
                        .Where(e => e.Type == AttendanceConstants.PTCheckIn)
                        .Select(e => e.Timestamp)
                        .FirstOrDefault();

                    DateTime? lastOut = events
                        .Where(e => e.Type == AttendanceConstants.PTCheckOut)
                        .Select(e => e.Timestamp)
                        .LastOrDefault();

                    if (!firstIn.HasValue && events.Any())
                        firstIn = events.First().Timestamp;

                    // Breaks OUT→IN
                    var breakPairs = new List<(DateTime start, DateTime end)>();
                    DateTime? openOut = null;

                    foreach (var ev in events)
                    {
                        if (ev.Type == AttendanceConstants.PTCheckOut && openOut is null)
                            openOut = ev.Timestamp;
                        else if (ev.Type == AttendanceConstants.PTCheckIn && openOut is not null)
                        {
                            breakPairs.Add((openOut.Value, ev.Timestamp));
                            openOut = null;
                        }
                    }

                    var breakMinutes = (decimal)breakPairs.Sum(x => (x.end - x.start).TotalMinutes);

                    // Calculate hours
                    decimal? workingHours = null;
                    decimal? totalHours = null;

                    if (firstIn.HasValue && lastOut.HasValue)
                    {
                        var end = lastOut.Value;
                        if (end < firstIn.Value)
                            end = end.AddDays(1);

                        decimal totalMin = (decimal)(end - firstIn.Value).TotalMinutes;
                        decimal workMin = totalMin - breakMinutes;

                        totalHours = ConvertMinutesToHHmm(totalMin);
                        workingHours = ConvertMinutesToHHmm(workMin);

                        AppLogger.Info($"[RecalcShift] IN={firstIn} OUT={lastOut} TotalMin={totalMin} BreakMin={breakMinutes} Working(HH.mm)={workingHours}");
                    }

                    // Attendance policy for this date
                    var policyConfig = await _repo.GetPolicyConfigForUserOnDateAsync(userId, d, ct);

                    // Determine status (P/H/HD/A)
                    string statusCode = await DetermineStatusCodeForRecalc(userId, d, shift, firstIn, lastOut, workingHours, ct);
                    var statusId = await _repo.GetStatusIdByCodeAsync(statusCode, ct);

                    // Upsert daily attendance
                    var daily = await _repo.GetDailyAsync(userId, d, ct) ?? new DailyAttendance
                    {
                        UserId = userId,
                        AttendanceDate = d,
                        CreatedBy = userId,
                        IsActive = true
                    };

                    daily.CheckInTime = firstIn.HasValue ? ToUtc(firstIn.Value) : null;
                    daily.CheckOutTime = lastOut.HasValue ? ToUtc(lastOut.Value) : null;
                    daily.TotalHours = totalHours;
                    daily.WorkingHours = workingHours;
                    daily.BreakHours = ConvertMinutesToHHmm(breakMinutes);
                    daily.AttendanceStatusId = statusId;

                    // ------------------------------
                    // COMPOFF LOGIC (scheduler only)
                    // ------------------------------
                    try
                    {
                        var isHoliday = await _repo.IsHolidayAsync(userId, d, ct);
                        var isWeeklyOff = await _repo.IsWeeklyOffAsync(userId, d, ct);

                        if ((isHoliday || isWeeklyOff) && workingHours is not null && workingHours > 0)
                        {
                            // Required hours comes ONLY from attendance policy
                            decimal requiredHours =
                                (policyConfig?.MinWorkingHours is decimal mw && mw > 0)
                                    ? mw
                                    : _rules.DefaultRequiredHours;

                            AppLogger.Info($"[CompOff][RecalcShift] RequiredHours={requiredHours}");

                            // Load comp-off policy for employee
                            var leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(
                                companyId: emp.CompanyId,
                                branchId: emp.BranchId,
                                empTypeId: emp.EmpTypeId ?? 0);

                            var compOffPolicy = leavePolicies?
                                .FirstOrDefault(lp => lp.LeaveShortCode == LeaveConstants.LeaveTypeCodeCompOff);

                            if (compOffPolicy != null)
                            {
                                if (workingHours >= requiredHours)
                                {
                                    await _compOffService.CreateAsync(
                                        userId,
                                        d,
                                        workingHours.Value,
                                        requiredHours,
                                        ct);

                                    AppLogger.Info($"[CompOff][RecalcShift] Created | User={userId} Date={d}");
                                }
                                else
                                {
                                    AppLogger.Info($"[CompOff][RecalcShift] Not eligible | Worked={workingHours} < Required={requiredHours}");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        AppLogger.Error($"[CompOff][RecalcShift] Error: {ex.Message}");
                    }

                    await _repo.UpsertDailyAsync(daily, ct);
                    AppLogger.Info($"[RecalcShift] Updated | User={userId} | Date={d} | WorkHr={workingHours} | Status={statusCode}");
                }
                catch (Exception ex)
                {
                    AppLogger.Error($"[RecalcShift] Error processing {userId} on {d}: {ex}");
                }
            }

            AppLogger.Info($"[RecalcShift] Completed attendance recalculation | User={userId}");
            return true;
        }

        private async Task<string> DetermineStatusCodeForRecalc(int uid, DateOnly date, AssignedShiftDto? shift, DateTime? checkIn, DateTime? checkOut, decimal? workingHours, CancellationToken ct)
        {
            if (!checkIn.HasValue || !checkOut.HasValue || workingHours is null || workingHours <= 0m)
                return AttendanceConstants.Absent;

            // decide required hours
            var policyMin = await _repo.GetRequiredHoursFromPolicyOnDateAsync(uid, date, ct);
            // Commented for master shift service 

            //var required = (shift is not null && shift.RequiredHours > 0m)
            //    ? shift.RequiredHours
            //    : (policyMin ?? _rules.DefaultRequiredHours);

            //if (workingHours >= required) return AttendanceConstants.Present;

            var policyCfg = await _repo.GetPolicyConfigForUserOnDateAsync(uid, date, ct);
            var grace = TimeSpan.FromMinutes(policyCfg?.GracePeriodMinutes ?? _rules.GraceMinutes);

            DateTime mid;
            if (shift is not null)
            {
                var start = ToUtc(Combine(date, shift.StartTime));
                var end = ToUtc(Combine(date, shift.EndTime));
                if (shift.CrossMidnight || end <= start) end = end.AddDays(1);
                var dur = end - start;
                mid = start + TimeSpan.FromTicks(dur.Ticks / 2);
            }
            else
            {
                var dur = checkOut.Value - checkIn.Value;
                mid = checkIn.Value + TimeSpan.FromTicks(dur.Ticks / 2);
            }

            if (workingHours >= Math.Max(1m, _rules.MinHalfDayHours))
            {
                if (checkOut.Value <= mid + grace) return AttendanceConstants.FirstHalf;
                if (checkIn.Value >= mid - grace) return AttendanceConstants.SecondHalf;
            }

            return AttendanceConstants.Absent;
        }

        private static DateTime Combine(DateOnly d, TimeSpan t) =>
            DateTime.SpecifyKind(new DateTime(d.Year, d.Month, d.Day, t.Hours, t.Minutes, t.Seconds), DateTimeKind.Utc);

        private static DateTime ToUtc(DateTime dt)
        {
            if (dt.Kind == DateTimeKind.Utc) return dt;
            if (dt.Kind == DateTimeKind.Unspecified) return DateTime.SpecifyKind(dt, DateTimeKind.Local).ToUniversalTime();
            return dt.ToUniversalTime();
        }

        /// <summary>
        /// Converts total minutes to HH.mm clock-style decimal (e.g., 7h30m → 7.30).
        /// </summary>
        private static decimal ConvertMinutesToHHmm(decimal totalMinutes)
        {
            if (totalMinutes <= 0) return 0m;
            int hours = (int)(totalMinutes / 60);
            int minutes = (int)(totalMinutes % 60);
            decimal formatted = hours + (minutes / 100m);
            return Math.Round(formatted, 2, MidpointRounding.AwayFromZero);
        }
        private static double HaversineMeters(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371000.0; // meters
            static double ToRad(double d) => d * Math.PI / 180.0;

            var dLat = ToRad(lat2 - lat1);
            var dLon = ToRad(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                    + Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2))
                    * Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }
    }
}
