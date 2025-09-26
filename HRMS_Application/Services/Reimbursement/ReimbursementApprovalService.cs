using HRMS_Application.Interfaces;
using HRMS_Domain.Models.DTOs.Reimbursement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Reimbursement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HRMS_Application.Services
{
    public class ReimbursementApprovalService : IReimbursementApprovalService
    {
        private readonly IReimbursementApprovalRepository _repository;

        public ReimbursementApprovalService(IReimbursementApprovalRepository repository)
        {
            _repository = repository;
        }

        public async Task<ApprovalUpdateDto?> GetByIdAsync(int id)
        {
            var approval = await _repository.GetByIdAsync(id);
            if (approval == null)
                return null;

            return MapToDto(approval);
        }

        public async Task<IEnumerable<ApprovalUpdateDto>> GetAllAsync()
        {
            var approvals = await _repository.GetAllAsync();
            return approvals.Select(MapToDto);
        }

        public async Task<ApprovalUpdateDto> CreateAsync(ApprovalUpdateDto dto)
        {
            var approval = new ReimbursementApproval
            {
                EmployeeId = dto.EmployeeId,
                ReimbursementId = dto.ReimbursementId,
                Status = dto.Status,
                RoleId = dto.RoleId,
                CreatedAt = DateTime.UtcNow,
                Comments = dto.Comments,
                ApprovedBy = dto.ApprovedBy,
                ApprovedAt = dto.ApprovedAt,
                CompanyId = dto.CompanyId,
                BranchId = dto.BranchId,      
                CreatedBy = dto.CreatedBy, 
            };

            await _repository.AddAsync(approval);

            dto.ReimbursementApprovalId = approval.ReimbursementApprovalId;
            dto.Status = approval.Status;
            dto.CreatedAt = approval.CreatedAt;

            return dto;
        }

        public async Task<ApprovalUpdateDto> UpdateAsync(int id, ApprovalUpdateDto dto)
        {
            var approval = await _repository.GetByIdAsync(id);
            if (approval == null) throw new Exception("Approval not found");

            approval.Comments = dto.Comments;
            approval.ApprovedBy = dto.ApprovedBy;
            approval.ApprovedAt = DateTime.UtcNow;

            // Approval workflow based on roles and status
            if (approval.RoleId == 56 && dto.Status == "Approved") // Development Manager
            {
                approval.RoleId = 6; // Move to HR Manager
                approval.Status = dto.Status;
            }
            else if (approval.RoleId == 6 && dto.Status == "Approved") // HR Manager
            {
                approval.RoleId = 55; // Move to Finance Manager
                approval.Status = dto.Status;
            }
            else if (approval.RoleId == 55 && dto.Status == "Approved") // Finance Manager
            {
                approval.Status = "Closed"; // Final approval
            }
            else if (dto.Status == "Rejected")
            {
                approval.Status = "Rejected";
            }
            else
            {
                approval.Status = dto.Status;
            }

            await _repository.UpdateAsync(approval);

            return MapToDto(approval);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        private ApprovalUpdateDto MapToDto(ReimbursementApproval approval)
        {
            return new ApprovalUpdateDto
            {
                ReimbursementApprovalId = approval.ReimbursementApprovalId,
                ReimbursementId = approval.ReimbursementId,
                EmployeeId = approval.EmployeeId,
                Status = approval.Status,
                Comments = approval.Comments,
                ApprovedBy = approval.ApprovedBy,
                ApprovedAt = approval.ApprovedAt,
                CreatedAt = approval.CreatedAt,
                RoleId = approval.RoleId,
                CompanyId = approval.CompanyId,   // Added
                BranchId = approval.BranchId,     // Added
                CreatedBy = approval.CreatedBy    // Added
            };
        }
    }
}
