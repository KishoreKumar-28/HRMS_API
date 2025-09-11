using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class AttendancePunchRepository : IAttendancePunchRepository
    {
        private readonly HRMSDbContext _db;
        public AttendancePunchRepository(HRMSDbContext db) => _db = db;

        public async Task<int> GetPunchTypeIdByCodeAsync(string code, CancellationToken ct = default)
        {
            AppLogger.Info($"AttendancePunchRepository.GetPunchTypeIdByCodeAsync | Code={code}");
            var id = await _db.PunchTypeMasters
                .Where(x => x.PunchTypeCode == code && x.IsActive == true)
                .Select(x => x.PunchTypeId)
                .FirstOrDefaultAsync(ct);
            if (id == 0) throw new InvalidOperationException($"PunchType '{code}' not found/active.");
            return id;
        }

        public async Task<int> GetPunchModeIdByCodeAsync(string code, CancellationToken ct = default)
        {
            AppLogger.Info($"AttendancePunchRepository.GetPunchModeIdByCodeAsync | Code={code}");
            var id = await _db.PunchModeMasters
                .Where(x => x.PunchModeCode == code && x.IsActive == true)
                .Select(x => x.PunchModeId)
                .FirstOrDefaultAsync(ct);
            if (id == 0) throw new InvalidOperationException($"PunchMode '{code}' not found/active.");
            return id;
        }

        public async Task<int> GetStatusIdByCodeAsync(string statusCode, CancellationToken ct = default)
        {
            AppLogger.Info($"AttendancePunchRepository.GetStatusIdByCodeAsync | Code={statusCode}");
            var id = await _db.AttendanceStatusMasters
                .Where(s => s.StatusCode == statusCode && s.IsActive)
                .Select(s => s.StatusId)
                .FirstOrDefaultAsync(ct);
            if (id == 0) throw new InvalidOperationException($"Attendance status '{statusCode}' not found/active.");
            return id;
        }

        public async Task ValidateLocationForPunchAsync(int? locationId, decimal? lat, decimal? lon, CancellationToken ct = default)
        {
            AppLogger.Info($"AttendancePunchRepository.ValidateLocationForPunchAsync | LocationId={locationId}");

            if (locationId is null) return;

            var loc = await _db.AttendanceLocations.AsNoTracking()
                .FirstOrDefaultAsync(x => x.LocationId == locationId.Value && x.IsActive, ct);

            if (loc is null) throw new InvalidOperationException("Location not found or inactive.");

            if (loc.IsGeoFencingEnabled)
            {
                if (lat is null || lon is null) throw new InvalidOperationException("Latitude/Longitude are required for geo-fenced locations.");
                if (loc.Latitude is null || loc.Longitude is null || loc.RadiusMeters <= 0) throw new InvalidOperationException("Geo-fence settings are incomplete for this location.");

                var distanceMeters = HaversineMeters(
                    (double)lat.Value, (double)lon.Value,
                    (double)loc.Latitude.Value, (double)loc.Longitude.Value);

                if (distanceMeters > (double)loc.RadiusMeters) throw new InvalidOperationException("Outside the allowed geo-fence radius.");
            }
        }

        public async Task<AttendancePunch> InsertPunchAsync(AttendancePunch entity, CancellationToken ct = default)
        {
            AppLogger.Info($"AttendancePunchRepository.InsertPunchAsync | User={entity.UserId} TypeId={entity.PunchTypeId}");
            _db.AttendancePunches.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<List<AttendancePunch>> ListDayPunchesAsync(int userId, DateOnly attendanceDate, CancellationToken ct = default)
        {
            AppLogger.Info($"AttendancePunchRepository.ListDayPunchesAsync | User={userId} Date={attendanceDate}");
            return await _db.AttendancePunches
                .AsNoTracking()
                .Include(p => p.PunchType)
                .Include(p => p.PunchMode)
                .Where(p => p.UserId == userId && p.PunchDate == attendanceDate)
                .OrderBy(p => p.PunchDateTime)
                .ToListAsync(ct);
        }

        public Task<DailyAttendance?> GetDailyAsync(int userId, DateOnly attendanceDate, CancellationToken ct = default)
        {
            AppLogger.Info($"AttendancePunchRepository.GetDailyAsync | User={userId} Date={attendanceDate}");
            return _db.DailyAttendances.FirstOrDefaultAsync(d => d.UserId == userId && d.AttendanceDate == attendanceDate, ct);
        }

        public async Task UpsertDailyAsync(DailyAttendance daily, CancellationToken ct = default)
        {
            AppLogger.Info($"AttendancePunchRepository.UpsertDailyAsync | User={daily.UserId} Date={daily.AttendanceDate}");

            var existing = await _db.DailyAttendances
                .FirstOrDefaultAsync(d => d.UserId == daily.UserId && d.AttendanceDate == daily.AttendanceDate, ct);

            if (existing is null)
            {
                _db.DailyAttendances.Add(daily);
            }
            else
            {
                existing.CheckInTime = daily.CheckInTime;
                existing.CheckOutTime = daily.CheckOutTime;
                existing.TotalHours = daily.TotalHours;
                existing.WorkingHours = daily.WorkingHours;
                existing.BreakHours = daily.BreakHours;
                existing.AttendanceStatusId = daily.AttendanceStatusId;
            }

            await _db.SaveChangesAsync(ct);
        }

        public async Task<AssignedShiftDto?> GetAssignedShiftAsync(int userId, DateOnly date, CancellationToken ct = default)
        {
            AppLogger.Info($"AttendancePunchRepository.GetAssignedShiftAsync | User={userId} Date={date}");

            var dayStartUtc = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            var nextDayStartUtc = date.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

            var raw = await _db.AssignShifts
                .AsNoTracking()
                .Where(a => a.UserId == userId && a.IsActive && a.EffectiveFrom < nextDayStartUtc && a.EffectiveTo >= dayStartUtc)
                .OrderByDescending(a => a.EffectiveFrom)
                .Select(a => new { a.ShiftId, a.Shift.StartTime, a.Shift.EndTime, a.Shift.CrossMidnight, a.Shift.MinHours })
                .FirstOrDefaultAsync(ct);

            if (raw is null) return null;

            return new AssignedShiftDto(
                raw.ShiftId,
                ShiftDecimalToTimeSpan(raw.StartTime),
                ShiftDecimalToTimeSpan(raw.EndTime),
                raw.CrossMidnight,
                raw.MinHours);
        }

        private static TimeSpan ShiftDecimalToTimeSpan(decimal value)
        {
            if (value < 24m)
            {
                var hours = (int)Math.Floor(value);
                var minutes = (int)Math.Round((value - hours) * 60m, MidpointRounding.AwayFromZero);
                if (minutes == 60) { hours += 1; minutes = 0; }
                return new TimeSpan(hours, minutes, 0);
            }
            else
            {
                var iv = (int)Math.Round(value);
                var hours = iv / 100;
                var minutes = iv % 100;
                return new TimeSpan(hours, minutes, 0);
            }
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
