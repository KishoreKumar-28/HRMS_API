using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.Pagination;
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
        Task<PagedResult<JoiningInfoDto>> GetJoiningTodayAndFutureAsync(
                    int loggedUserId,
                    string? searchText,
                    int? pageNo,
                    int? pageSize,
                    string? sortOrder,
                    CancellationToken ct);

        /// <summary>
        /// Gets a paginated list of Pre-Offer/Post-Offer letters with filtering support
        /// </summary>
        /// <param name="candidateId">Optional filter by candidate ID</param>
        /// <param name="tempUserId">Optional filter by temporary user ID</param>
        /// <param name="employeeId">Optional filter by permanent employee ID</param>
        /// <param name="companyId">Optional filter by company ID</param>
        /// <param name="searchText">Optional search text for candidate name or position</param>
        /// <param name="pageNo">Page number (1-based)</param>
        /// <param name="pageSize">Number of items per page</param>
        /// <param name="sortOrder">Sort order: "asc" or "desc"</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns>Paginated list of pre-offer letter details</returns>
        Task<PagedResult<PreofferLetterListDto>> GetPreofferLettersAsync(
            int? candidateId,
            int? tempUserId,
            int? employeeId,
            Guid? companyId,
            string? searchText,
            int? pageNo,
            int? pageSize,
            string? sortOrder,
            CancellationToken ct);
    }
}
