using HRMS_Domain.Models.DTOs.UserManagement;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IPreviousEmployment
    {
        Task<IEnumerable<PreviousEmploymentDto>> GetPreviousEmploymentsAsync(
            int? userId = null,
            int? roleId = null,
            int? designationId = null,
            bool? isActive = null,
            CancellationToken ct = default);

        Task<bool> CreatePreviousEmploymentAsync(
            PreviousEmploymentInDto dto,
            int userIdFromToken,
            CancellationToken ct = default);

        Task<bool> UpdatePreviousEmploymentAsync(PreviousEmploymentUpdateDto dto, int userId, CancellationToken ct = default);

        Task<bool> DeletePreviousEmploymentAsync(
            int id,
            int deletedBy,
            string reasonText,
            CancellationToken ct = default);
    }
}
