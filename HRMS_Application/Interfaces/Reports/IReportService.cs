using HRMS_Domain.Models.DTOs.Biometric;

namespace HRMS_Application.Interfaces.Reports
{
    public interface IReportService
    {
        List<BiometricPunchDto> GetBiometricReport();
    }
}
