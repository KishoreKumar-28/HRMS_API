using Dapper;
using HRMS_Domain.Models.DTOs.Biometric;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Biometric;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace HRMS_Infrastructure.Repository.Biometric
{
    public sealed class BiometricContextResolver : IBiometricContextResolver
    {
        private const int BiometricDeviceTypeId = 5;

        private readonly string _hrmsConnStr;
        private readonly string _encryptionKey;

        public BiometricContextResolver(IConfiguration configuration)
        {
            _hrmsConnStr = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("HRMS DB not configured.");

            _encryptionKey =
                Environment.GetEnvironmentVariable("BIO_DB_ENCRYPTION_KEY")
                ?? throw new InvalidOperationException("BIO_DB_ENCRYPTION_KEY not set.");
        }

        public async Task<BiometricContext?> ResolveAsync(
            Guid companyId,
            short? branchId,
            CancellationToken ct)
        {
            const string sql = @"
                SELECT
                    pgp_sym_decrypt(bcm.""EncryptedConnectionString"", @Key)::TEXT
                        AS ""ConnectionString"",
                    bpt.""TablePattern"",
                    bpt.""UserColumnName"",
                    bpt.""DateTimeColumnName"",
                    bpt.""DirectionColumnName""
                FROM ""BiometricConnectionMaster"" bcm
                JOIN ""BiometricPunchTableConfig"" bpt
                  ON bpt.""BiometricConnectionId"" = bcm.""Id""
                WHERE bcm.""CompanyId"" = @CompanyId
                  AND bcm.""DeviceTypeId"" = @DeviceTypeId
                  AND (bcm.""BranchId"" = @BranchId OR bcm.""BranchId"" IS NULL)
                  AND bcm.""IsActive"" = TRUE
                  AND bpt.""IsActive"" = TRUE
                ORDER BY bcm.""BranchId"" DESC
                LIMIT 1;";

            try
            {
                await using var conn = new NpgsqlConnection(_hrmsConnStr);
                return await conn.QuerySingleOrDefaultAsync<BiometricContext>(
                    sql,
                    new
                    {
                        CompanyId = companyId,
                        BranchId = branchId,
                        DeviceTypeId = BiometricDeviceTypeId,
                        Key = _encryptionKey
                    });
            }
            catch (Exception ex)
            {
                AppLogger.Error(
                    $"[BiometricContextResolver] ERROR | Company={companyId}, Branch={branchId}", ex);
                throw;
            }
        }
    }
}
