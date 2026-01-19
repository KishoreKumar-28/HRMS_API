using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.StatusService
{
    public interface IStatusService
    {
        Task<List<Status>> GetActiveStatusesAsync(CancellationToken cancellationToken = default);
        Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken);
    }
}
