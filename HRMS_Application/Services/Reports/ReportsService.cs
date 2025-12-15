using HRMS_Application.Interfaces.Reports;
using HRMS_Domain.Models.DTOs.Biometric;
using HRMS_Infrastructure.Interfaces.Biometric;

namespace HRMS_Application.Services.Reports
{
    public class ReportsService : IReportService
    {
        private readonly IBiometricRepository _biometricRepository;
        public ReportsService()
        {
                
        }

        public List<BiometricPunchDto> GetBiometricReport()
        {
            throw new NotImplementedException();
        }
    }
}
