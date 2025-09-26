using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Reimbursement
{
    public interface IReimbursementApprovalRepository
    {
        Task<ReimbursementApproval> GetByIdAsync(int id);
        Task<IEnumerable<ReimbursementApproval>> GetAllAsync();
        Task AddAsync(ReimbursementApproval approval);
        Task UpdateAsync(ReimbursementApproval approval);
        Task DeleteAsync(int id);

        Task<IEnumerable<ReimbursementApproval>> GetByStatusAsync(string status);
        Task<IEnumerable<ReimbursementApproval>> GetByEmployeeIdAsync(int employeeId);
    }
}
