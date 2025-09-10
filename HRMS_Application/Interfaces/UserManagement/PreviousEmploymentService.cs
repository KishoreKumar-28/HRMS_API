using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Infrastructure.Interfaces.UserManagement;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement
{
    public class PreviousEmploymentService : IPreviousEmploymentService
    {
        private readonly IPreviousEmployment _previousEmploymentRepo;

        public PreviousEmploymentService(IPreviousEmployment previousEmploymentRepo)
        {
            _previousEmploymentRepo = previousEmploymentRepo;
        }

        public async Task<IEnumerable<PreviousEmploymentDto>> GetPreviousEmploymentsAsync(
            int? userId = null,
            int? roleId = null,
            int? designationId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            return await _previousEmploymentRepo.GetPreviousEmploymentsAsync(userId, roleId, designationId, isActive, ct);
        }

        public async Task<bool> CreatePreviousEmploymentAsync(PreviousEmploymentInDto dto, int userIdFromToken, CancellationToken ct = default)
        {
            return await _previousEmploymentRepo.CreatePreviousEmploymentAsync(dto, userIdFromToken, ct);
        }

        public async Task<bool> UpdatePreviousEmploymentAsync(PreviousEmploymentUpdateDto dto, int userIdFromToken, CancellationToken ct = default)
        {
            return await _previousEmploymentRepo.UpdatePreviousEmploymentAsync(dto, userIdFromToken, ct);
        }

        public async Task<bool> DeletePreviousEmploymentAsync(int id, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            return await _previousEmploymentRepo.DeletePreviousEmploymentAsync(id, deletedBy, reasonText, ct);
        }
    }
}
