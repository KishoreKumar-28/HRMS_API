using HRMS_Domain.Models.DTOs.UserManagement;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IPreviousEmploymentService
    {
        Task<IEnumerable<PreviousEmploymentDto>> GetPreviousEmploymentsAsync(
            int? userId = null,
            int? roleId = null,
            int? designationId = null,
            bool? isActive = null,
            CancellationToken ct = default);

        Task<bool> CreatePreviousEmploymentAsync(PreviousEmploymentInDto dto, int userIdFromToken, CancellationToken ct = default);

        Task<bool> UpdatePreviousEmploymentAsync(PreviousEmploymentUpdateDto dto, int userIdFromToken, CancellationToken ct = default);

        Task<bool> DeletePreviousEmploymentAsync(int id, int deletedBy, string reasonText, CancellationToken ct = default);
    }
}
