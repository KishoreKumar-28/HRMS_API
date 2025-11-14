using HRMS_Domain.Models.DTOs.Dashboard;

namespace HRMS_Infrastructure.Interfaces.Dashboard
{
    /// <summary>
    /// Repository interface for dashboard-related data retrieval operations.
    /// </summary>
    public interface IDashboardRepository
    {
        /// <summary>
        /// Gets a summary of key HR metrics for the specified company.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="year">Optional year filter for summary metrics.</param>
        /// <returns>A <see cref="SummaryDto"/> containing summary metrics.</returns>
        Task<SummaryDto> GetSummaryAsync(Guid companyId, CancellationToken ct, int? year = null);

        /// <summary>
        /// Gets the gender distribution across departments for the specified company.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="year">Optional year filter for gender distribution.</param>
        /// <returns>A <see cref="GenderDistributionDto"/> object.</returns>
        Task<GenderDistributionDto> GetGenderDistributionAsync(Guid companyId, CancellationToken ct, int? year = null);

        /// <summary>
        /// Gets leave statistics by department for the specified company.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="year">Optional year filter for leave statistics.</param>
        /// <returns>A list of <see cref="DepartmentLeaveDto"/> objects.</returns>
        Task<List<DepartmentLeaveDto>> GetLeaveByDepartmentAsync(Guid companyId, CancellationToken ct, int? year = null);

        /// <summary>
        /// Asynchronously retrieves a matrix of skills and their associated counts for the specified company.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company for which to retrieve the skills matrix.</param>
        /// <param name="ct">A cancellation token that can be used to cancel the asynchronous operation.</param>
        /// <param name="year">Optional year filter for skills matrix.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a list of skill count data
        /// transfer objects for the specified company. If the company has no associated skills, the list will be empty.</returns>
        Task<List<SkillCountDto>> GetSkillsMatrixAsync(Guid companyId, CancellationToken ct, int? year = null);

        /// <summary>
        /// Asynchronously calculates the percentage growth in headcount for the specified company over a defined
        /// period.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company for which to calculate headcount growth.</param>
        /// <param name="ct">A cancellation token that can be used to cancel the asynchronous operation.</param>
        /// <param name="year">Optional year filter for headcount growth.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the percentage growth in
        /// headcount as a decimal value. Returns 0 if no growth is detected.</returns>
        Task<decimal> GetHeadcountGrowthAsync(Guid companyId, CancellationToken ct, int? year = null);

        /// <summary>
        /// Asynchronously calculates the employee attrition rate for the specified company.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company for which to calculate the attrition rate.</param>
        /// <param name="ct">A cancellation token that can be used to cancel the asynchronous operation.</param>
        /// <param name="year">Optional year filter for attrition rate.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the attrition rate as a decimal
        /// value, where 0 represents no attrition and 1 represents 100% attrition.</returns>
        Task<decimal> GetAttritionRateAsync(Guid companyId, CancellationToken ct, int? year = null);

        /// <summary>
        /// Gets contract type distribution across departments for the specified company.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="year">Optional year filter for contract type distribution.</param>
        /// <returns>A list of <see cref="ContractTypeDistributionDto"/> objects.</returns>
        Task<List<ContractTypeDistributionDto>> GetContractTypeDistributionAsync(Guid companyId, CancellationToken ct, int? year = null);

        /// <summary>
        /// Gets the monthly workforce flow for the specified company.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="year">Optional year filter for workforce flow.</param>
        /// <returns>A list of <see cref="MonthlyWorkforceFlowDto"/> objects.</returns>
        Task<List<MonthlyWorkforceFlowDto>> GetMonthlyWorkforceFlowAsync(Guid companyId, CancellationToken ct, int? year = null);

        /// <summary>
        /// Gets the monthly headcount trend for the specified company.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="year">Optional year filter for headcount trend.</param>
        /// <returns>A list of <see cref="MonthlyHeadcountTrendDto"/> objects.</returns>
        Task<List<MonthlyHeadcountTrendDto>> GetMonthlyHeadcountTrendAsync(Guid companyId, CancellationToken ct, int? year = null);

        /// <summary>
        /// Gets the monthly billable vs non-billable employee data for the specified company.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <param name="year">Optional year filter for billable vs non-billable data.</param>
        /// <returns>A list of <see cref="MonthlyBillableVsNonBillableDto"/> objects.</returns>
        Task<List<MonthlyBillableVsNonBillableDto>> GetMonthlyBillableVsNonBillablesAsync(Guid companyId, CancellationToken ct, int? year = null);
    }
}
