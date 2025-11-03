using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Infrastructure.Interfaces.TalentAcquisition
{
    public interface IMRFPrefixRepo
    {
        /// <summary>
        /// Creates a new MRF prefix entry.
        /// </summary>
        Task<int> CreatePrefixAsync(MrfPrefixMaster entity, CancellationToken ct);

        /// <summary>
        /// Updates an existing MRF prefix entry.
        /// </summary>
        Task UpdatePrefixAsync(MrfPrefixMaster entity, CancellationToken ct);

        /// <summary>
        /// Soft deletes an MRF prefix by marking it inactive.
        /// </summary>
        Task DeletePrefixAsync(int prefixId, int userId, CancellationToken ct);

        /// <summary>
        /// Retrieves an MRF prefix record by its ID.
        /// </summary>
        Task<MrfPrefixMaster?> GetPrefixByIdAsync(int prefixId, CancellationToken ct);

        /// <summary>
        /// Checks if a prefix already exists for a specific company.
        /// </summary>
        Task<bool> ExistsPrefixAsync(string prefix, Guid companyId, CancellationToken ct);

        /// <summary>
        /// Retrieves paginated and filtered MRF prefix records.
        /// </summary>
        Task<PagedResult<MrfPrefixLoadDto>> GetPrefixesPagedAsync(
            string? searchText,
            Guid? companyId,
            bool? isActive,
            int? pageNo,
            int? pageSize,
            CancellationToken ct);
    }
}
