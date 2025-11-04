using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Interfaces.TalentAcquisition
{
    public interface IMRFPrefixService
    {
        /// <summary>
        /// Creates a new MRF Prefix entry.
        /// </summary>
        Task<bool> CreatePrefixAsync(MrfPrefixInDto dto, CancellationToken ct);

        /// <summary>
        /// Updates an existing MRF Prefix entry.
        /// </summary>
        Task<bool> UpdatePrefixAsync(MrfPrefixInDto dto, CancellationToken ct);

        /// <summary>
        /// Deletes an existing MRF Prefix entry.
        /// </summary>
        Task<bool> DeletePrefixAsync(int prefixId, string? reason, CancellationToken ct);

        /// <summary>
        /// Retrieves an MRF Prefix by its ID.
        /// </summary>
        Task<MrfPrefixMaster?> GetPrefixByIdAsync(int prefixId, CancellationToken ct);

        /// <summary>
        /// Retrieves a paged list of MRF Prefix records.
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
