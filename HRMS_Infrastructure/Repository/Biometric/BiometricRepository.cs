using Dapper;
using HRMS_Domain.Models.DTOs.Biometric;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Biometric;
using Microsoft.Data.SqlClient;

namespace HRMS_Infrastructure.Services.Biometric
{
    public sealed class BiometricRepository : IBiometricRepository
    {
        private readonly IBiometricContextResolver _resolver;

        public BiometricRepository(
            IBiometricContextResolver resolver,
            IAuditRepository audit)
        {
            _resolver = resolver;
        }

        private static string ResolveTable(string pattern, DateOnly date) =>
            pattern.Replace("{MM}", date.Month.ToString())
                   .Replace("{YYYY}", date.Year.ToString());

        public async Task<(DateTime? inTime, DateTime? outTime)> GetInOutAsync(
            Guid companyId,
            short? branchId,
            string employeeCode,
            DateOnly date,
            CancellationToken ct)
        {
            var ctx = await _resolver.ResolveAsync(companyId, branchId, ct);
            if (ctx == null) return (null, null);

            using var conn = new SqlConnection(ctx.ConnectionString);
            string table = ResolveTable(ctx.TablePattern, date);

            string sql = $@"
            SELECT
                MIN([{ctx.DateTimeColumnName}]) AS InTime,
                MAX([{ctx.DateTimeColumnName}]) AS OutTime
            FROM [{table}]
            WHERE [{ctx.UserColumnName}] = @empCode
              AND CAST([{ctx.DateTimeColumnName}] AS date) = @dt";

            return await conn.QuerySingleOrDefaultAsync<(DateTime?, DateTime?)>(
                sql,
                new
                {
                    empCode = employeeCode,
                    dt = date.ToDateTime(TimeOnly.MinValue)
                });
        }

        public async Task<bool> HasCheckInAsync(
            Guid companyId,
            short? branchId,
            string employeeCode,
            DateOnly date,
            CancellationToken ct)
        {
            var (inTime, _) =
                await GetInOutAsync(companyId, branchId, employeeCode, date, ct);
            return inTime.HasValue;
        }

        public async Task<List<BiometricPunchDto>> GetLogsBetween(
            Guid companyId,
            short? branchId,
            string empCode,
            DateTime start,
            DateTime end,
            CancellationToken ct)
        {
            var ctx = await _resolver.ResolveAsync(companyId, branchId, ct);
            if (ctx == null) return new();

            using var conn = new SqlConnection(ctx.ConnectionString);
            string table = ResolveTable(ctx.TablePattern, DateOnly.FromDateTime(start));

            string sql = $@"
            SELECT
                [{ctx.DateTimeColumnName}] AS LogDate,
                {(ctx.DirectionColumnName != null ? $"[{ctx.DirectionColumnName}]" : "NULL")} AS Direction
            FROM [{table}]
            WHERE [{ctx.UserColumnName}] = @empCode
              AND [{ctx.DateTimeColumnName}] BETWEEN @start AND @end
            ORDER BY [{ctx.DateTimeColumnName}]";

            return (await conn.QueryAsync<BiometricPunchDto>(
                sql, new { empCode, start, end })).ToList();
        }
        public async Task<List<BiometricPunchDto>> GetBiometricLogsForEmployeeCodesAsync(
    Guid companyId,
    short? branchId,
    List<string> employeeCodes,
    DateTime start,
    DateTime end,
    CancellationToken ct)
        {
            if (employeeCodes == null || employeeCodes.Count == 0)
                return new List<BiometricPunchDto>();

            // 1️⃣ Resolve biometric context ONCE
            var ctx = await _resolver.ResolveAsync(companyId, branchId, ct);
            if (ctx == null)
                return new List<BiometricPunchDto>();

            using var conn = new SqlConnection(ctx.ConnectionString);

            var results = new List<BiometricPunchDto>();

            // 2️⃣ Determine affected months (same as your earlier logic)
            var months = Enumerable.Range(0, (end.Date - start.Date).Days + 1)
                .Select(d => start.Date.AddDays(d))
                .GroupBy(d => new { d.Year, d.Month })
                .Select(g => g.Key);

            foreach (var m in months)
            {
                ct.ThrowIfCancellationRequested();

                string table = ctx.TablePattern
                    .Replace("{MM}", m.Month.ToString("D2"))
                    .Replace("{YYYY}", m.Year.ToString());

                string sql = $@"
            SELECT
                [{ctx.UserColumnName}] AS EmployeeCode,
                [{ctx.DateTimeColumnName}] AS LogDate,
                {(ctx.DirectionColumnName != null ? $"[{ctx.DirectionColumnName}]" : "NULL")} AS Direction
            FROM [{table}]
            WHERE [{ctx.UserColumnName}] IN @empCodes
              AND [{ctx.DateTimeColumnName}] BETWEEN @start AND @end
            ORDER BY [{ctx.DateTimeColumnName}];";

                var rows = await conn.QueryAsync<BiometricPunchDto>(
                    sql,
                    new
                    {
                        empCodes = employeeCodes,
                        start,
                        end
                    });

                results.AddRange(rows);
            }

            return results;
        }
    }
}
