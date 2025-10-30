using HRMS_Domain.Models.DTOs.Email;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Email
{
    public interface IEmailConfigurationService
    {
        Task<EmailConfigurationDto> SaveAsync(EmailConfigurationDto dto, int userId, CancellationToken ct);
        Task<IEnumerable<EmailConfigurationDto>> GetAsync(long? id, Guid companyId, short? branchId, CancellationToken ct);
        Task<EmailConfigurationDto> UpdateAsync(long id, EmailConfigurationDto dto, int userId, CancellationToken ct);
        Task<bool> SoftDeleteAsync(long id, int userId, CancellationToken ct);
    }
}
