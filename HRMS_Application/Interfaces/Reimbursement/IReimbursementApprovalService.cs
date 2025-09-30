using HRMS_Domain.Models.DTOs.Reimbursement;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HRMS_Application.Services
{
    public interface IReimbursementApprovalService
    {
        Task<ApprovalUpdateDto?> GetByIdAsync(int id);
        Task<IEnumerable<ApprovalUpdateDto>> GetAllAsync();
        Task<ApprovalUpdateDto> CreateAsync(ApprovalUpdateDto approvalDto);
        Task<ApprovalUpdateDto> UpdateAsync(int id, ApprovalUpdateDto updateDto);
        Task DeleteAsync(int id);
    }
}
