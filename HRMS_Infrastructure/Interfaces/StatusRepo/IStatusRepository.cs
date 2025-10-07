using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.StatusRepo
{
    public interface IStatusRepository
    {
        Task<List<Status>> GetActiveStatusesAsync(CancellationToken cancellationToken = default);
        Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken);
        Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken);
        Task<bool> ExistsAsync(int statusId, CancellationToken ct = default);
       
    }
}
