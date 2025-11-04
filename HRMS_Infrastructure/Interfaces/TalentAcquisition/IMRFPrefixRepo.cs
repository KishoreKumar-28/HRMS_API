using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.TalentAcquisition
{
    public interface IMRFPrefixRepo
    {
        /// <summary>
        /// Creates a new MRF Prefix record.
        /// </summary>
        Task<int> CreatePrefixAsync(MrfPrefixMaster entity, CancellationToken ct);

        /// <summary>
        /// Updates an existing MRF Prefix record.
        /// </summary>
        Task UpdatePrefixAsync(MrfPrefixMaster entity, CancellationToken ct);

        /// <summary>
        /// Soft deletes a prefix by setting IsActive = false.
        /// </summary>
        Task DeletePrefixAsync(int prefixId, int userId, CancellationToken ct);

        /// <summary>
        /// Gets a prefix record by its ID.
        /// </summary>
        Task<MrfPrefixMaster?> GetPrefixByIdAsync(int prefixId, CancellationToken ct);

        /// <summary>
        /// Checks if a prefix already exists for a given company.
        /// </summary>
        Task<bool> ExistsPrefixAsync(string prefix, Guid companyId, CancellationToken ct);

        /// <summary>
        /// Gets paginated prefix records.
        /// </summary>
        Task<PagedResult<MrfPrefixLoadDto>> GetPrefixesPagedAsync(
            string? searchText,
            Guid? companyId,
            bool? isActive,
            int? pageNo,
            int? pageSize,
            CancellationToken ct);

        /// <summary>
        /// Updates sequence for a company’s MRF prefix.
        /// </summary>
        Task UpdateSequenceAsync(Guid companyId, int sequence, int loggedUser, CancellationToken ct = default);

        /// <summary>
        /// Gets all prefixes (non-paged), optionally filtered by company or IsActive.
        /// </summary>
        Task<IEnumerable<MrfPrefixLoadDto>> GetPrefixesAsync(
            Guid? companyId = null,
            bool? isActive = true,
            string? sortOrder = "asc",
            CancellationToken ct = default);
    }
}
