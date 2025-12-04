using HRMS_Domain.Models.DTOs.UserOnboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserOnboarding
{
    public interface IPreofferEmployeeDetailService
    {
        ESISalaryBreakupResult CalculateESISalaryBreakup(decimal annualCTC, decimal pfMonthly, decimal performancePay, decimal retentionPay, decimal medicalInsurance);
        SalaryBreakupResult CalculateSalaryBreakup(decimal annualCTC, decimal pfMonthly, decimal performancePay, decimal retentionPay, decimal medicalInsurance);
        Task<bool> CreatePreofferEmployeeDetailAsync(PreofferEmployeeDetailCreateDto dto, CancellationToken ct);
        Task<PreofferEmployeeDetailDto?> GetPreofferEmployeeDetailByTempUserIdAsync(int tempUserId, CancellationToken ct);
        Task<bool> SendAppointmentLetter(int tempUserId, CancellationToken ct);
        Task<bool> UpdateAcceptOffer(int tempUserId, CancellationToken ct);
        Task<bool> UpdatePreofferEmployeeDetailAsync(PreofferEmployeeDetailUpdateDto dto, CancellationToken ct);
        Task<bool> UpdateRejectOffer(int tempUserId, CancellationToken ct);
        Task<IReadOnlyList<JoiningInfoDto>> GetJoiningTodayAndFutureAsync(int loggedUserId, CancellationToken ct);

    }
}
