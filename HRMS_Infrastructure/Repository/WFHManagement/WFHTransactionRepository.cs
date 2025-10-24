using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Infrastructure.Interfaces.WFHManagement;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.WFHManagement
{
    public class WFHTransactionRepository : IWFHTransactionRepository
    {
        private readonly HRMSDbContext _context;

        public WFHTransactionRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<WfhTransactionDto> CreateWfhTransactionAsync(WfhTransactionDto wfhTransactionDto)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> DeleteWfhTransactionAsync(long wfhTransactionId, int deletedBy)
        {
            throw new NotImplementedException();
        }

        public async Task<WfhTransactionDto> GetWfhTransactionByIdAsync(long id)
        {
            return await _context.Wfhtransactions
                 .AsNoTracking()
                 .Include(t => t.Emp)
                 .Where(t => t.WfhtransactionId == id)
                 .Select(t => new WfhTransactionDto
                 {
                     WfhtransactionId = t.WfhtransactionId,
                     EmpId = t.EmpId,
                     EmployeeName = t.Emp.UserName,
                     FromDate = t.FromDate,
                     ToDate = t.ToDate,
                     NumberOfDays = t.NumberOfDays,
                     Wfhreason = t.Wfhreason,
                     Remarks = t.Remarks,
                     Status = t.Status,
                     StatusName = LeaveStatusConstants.ToDisplayText(t.Status),
                     StatusChangedBy = t.StatusChangedBy,
                     IsMedical = t.IsMedical,
                     WfhReasonDocument = t.WfhreasonDocument,
                     EmergencyContact = t.EmergencyContact,
                     IsActive = t.IsActive,
                     CreatedBy = t.CreatedBy,
                     EditedBy = t.EditedBy,
                     CreatedAt = t.CreatedAt,
                     UpdatedAt = t.UpdatedAt,
                     AuditId = t.AuditId
                 })
                 .FirstOrDefaultAsync() ?? new();
        }

        public async Task<IQueryable<WfhTransactionDto>> QueryWfhTransactions()
        {
            return await Task.FromResult(
             _context.Wfhtransactions
                     .AsNoTracking()
                     .Include(t => t.Emp)
                     .Select(t => new WfhTransactionDto
                     {
                         WfhtransactionId = t.WfhtransactionId,
                         EmpId = t.EmpId,
                         EmployeeName = t.Emp.UserName,
                         FromDate = t.FromDate,
                         ToDate = t.ToDate,
                         NumberOfDays = t.NumberOfDays,
                         Wfhreason = t.Wfhreason,
                         Remarks = t.Remarks,
                         Status = t.Status,
                         StatusName = LeaveStatusConstants.ToDisplayText(t.Status),
                         StatusChangedBy = t.StatusChangedBy,
                         IsMedical = t.IsMedical,
                         WfhReasonDocument = t.WfhreasonDocument,
                         EmergencyContact = t.EmergencyContact,
                         IsActive = t.IsActive,
                         CreatedBy = t.CreatedBy,
                         EditedBy = t.EditedBy,
                         CreatedAt = t.CreatedAt,
                         UpdatedAt = t.UpdatedAt,
                         AuditId = t.AuditId
                     })
            );
        }

        public async Task<WfhTransactionDto> UpdateWfhTransactionAsync(WfhTransactionDto wfhTransactionDto)
        {
            throw new NotImplementedException();
        }
    }
}
