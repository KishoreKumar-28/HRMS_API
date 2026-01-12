using HRMS_Domain.Models.DTOs.Biometric;

namespace HRMS_Infrastructure.Interfaces.Biometric
{
    public interface IBiometricContextResolver
    {
        Task<BiometricContext?> ResolveAsync(
            Guid companyId,
            short? branchId,
            CancellationToken ct);
    }
}
