using Dapper;
using HRMS_Domain.Models.DTOs.Biometric;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Biometric;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace HRMS_Infrastructure.Services.Biometric
{
    /// <inheritdoc />
    public sealed class BiometricRepository : IBiometricRepository
    {
        private readonly string _connStr;
        private readonly IAuditRepository _audit;

        public BiometricRepository(IConfiguration config, IAuditRepository audit)
        {
            _connStr = config.GetConnectionString("BiometricConnection")
                ?? throw new InvalidOperationException("BiometricConnection not configured.");

            _audit = audit;
        }

        /// <inheritdoc />
        public async Task<(DateTime? inTime, DateTime? outTime)> GetInOutAsync(
            string employeeCode,
            DateOnly date,
            CancellationToken ct = default)
        {
            Guid jobId = Guid.NewGuid();
            AppLogger.Info($"[BioRepo.GetInOut] START | EmpCode={employeeCode} Date={date}");

            await _audit.AddAsync(
                "BiometricRepository",
                jobId.ToString(),
                employeeCode,
                new { employeeCode, date },
                "[BIO_INOUT_START]",
                1,
                ct);

            try
            {
                using var conn = new SqlConnection(_connStr);
                string table = $"DeviceLogs_{date.Month:00}_{date.Year}";

                string sql = $@"
                    SELECT MIN(LogDate) AS InTime, MAX(LogDate) AS OutTime
                    FROM [{table}]
                    WHERE UserId = @empCode
                      AND DeviceId IN (19, 20)
                      AND CAST(LogDate AS date) = @dt;";

                var result = await conn.QuerySingleOrDefaultAsync<(DateTime?, DateTime?)>(
                    sql,
                    new
                    {
                        empCode = employeeCode,
                        dt = date.ToDateTime(TimeOnly.MinValue)
                    });

                await _audit.AddAsync(
                    "BiometricRepository",
                    jobId.ToString(),
                    employeeCode,
                    new { employeeCode, date, result },
                    "[BIO_INOUT_COMPLETE]",
                    1,
                    ct);

                AppLogger.Info($"[BioRepo.GetInOut] COMPLETE | EmpCode={employeeCode} In={result.Item1} Out={result.Item2}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[BioRepo.GetInOut] ERROR | EmpCode={employeeCode} | {ex.Message}", ex);

                await _audit.AddAsync(
                    "BiometricRepository",
                    jobId.ToString(),
                    employeeCode,
                    new { employeeCode, date, ex.Message },
                    "[BIO_INOUT_ERROR]",
                    1,
                    ct);

                throw;
            }
        }

        /// <inheritdoc />
        public async Task<bool> HasCheckInAsync(
            string employeeCode,
            DateOnly date,
            CancellationToken ct = default)
        {
            AppLogger.Info($"[BioRepo.HasCheckIn] START | EmpCode={employeeCode} Date={date}");

            try
            {
                var (inTime, _) = await GetInOutAsync(employeeCode, date, ct);
                bool result = inTime.HasValue;

                AppLogger.Info($"[BioRepo.HasCheckIn] COMPLETE | EmpCode={employeeCode} HasIn={result}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[BioRepo.HasCheckIn] ERROR | EmpCode={employeeCode} | {ex.Message}", ex);
                throw;
            }
        }

        /// <inheritdoc />
        public async Task<List<BiometricPunchDto>> GetLogsBetween(
            string empCode,
            DateTime start,
            DateTime end,
            CancellationToken ct)
        {
            Guid jobId = Guid.NewGuid();
            AppLogger.Info($"[BioRepo.GetLogsBetween] START | EmpCode={empCode} Window={start}→{end}");

            await _audit.AddAsync(
                "BiometricRepository",
                jobId.ToString(),
                empCode,
                new { empCode, start, end },
                "[BIO_LOGS_START]",
                1,
                ct);

            try
            {
                using var conn = new SqlConnection(_connStr);

                string table = $"DeviceLogs_{start.Month:00}_{start.Year}";
                string sql = $@"
                    SELECT LogDate, Direction
                    FROM [{table}]
                    WHERE UserId = @empCode
                      AND LogDate BETWEEN @start AND @end
                    ORDER BY LogDate";

                var result = (await conn.QueryAsync<BiometricPunchDto>(sql, new { empCode, start, end }))
                    .ToList();

                await _audit.AddAsync(
                    "BiometricRepository",
                    jobId.ToString(),
                    empCode,
                    new { Count = result.Count, start, end },
                    "[BIO_LOGS_COMPLETE]",
                    1,
                    ct);

                AppLogger.Info($"[BioRepo.GetLogsBetween] COMPLETE | EmpCode={empCode} Count={result.Count}");
                return result;
            }
            catch (Exception ex)
            {
                AppLogger.Error($"[BioRepo.GetLogsBetween] ERROR | EmpCode={empCode} | {ex.Message}", ex);

                await _audit.AddAsync(
                    "BiometricRepository",
                    jobId.ToString(),
                    empCode,
                    new { empCode, start, end, ex.Message },
                    "[BIO_LOGS_ERROR]",
                    1,
                    ct);

                throw;
            }
        }
        public async Task<List<BiometricPunchDto>> GetBiometricLogsForEmployeeCodesAsync(
            List<string> empCodes, DateTime startUtc, DateTime endUtc, CancellationToken ct)
        {
            var all = new List<BiometricPunchDto>();
            using var conn = new SqlConnection(_connStr);

            var months = Enumerable.Range(0, ((endUtc - startUtc).Days + 2))
                                   .Select(i => startUtc.AddDays(i))
                                   .GroupBy(d => new { d.Month, d.Year })
                                   .Select(g => g.Key)
                                   .ToList();

            foreach (var m in months)
            {
                string table = $"DeviceLogs_{m.Month:00}_{m.Year}";
                string sql = $@"
                                SELECT 
                                    UserId AS EmployeeCode,
                                    LogDate,
                                    Direction
                                FROM [{table}]
                                WHERE UserId IN @empCodes
                                  AND LogDate BETWEEN @s AND @e
                                ORDER BY LogDate
                            ";

                var rows = await conn.QueryAsync<BiometricPunchDto>(sql,
                    new { empCodes, s = startUtc, e = endUtc });

                all.AddRange(rows);
            }

            return all;
        }
    }
}
