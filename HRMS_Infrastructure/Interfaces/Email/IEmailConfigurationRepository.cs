using HRMS_Domain.Models.DTOs.Email;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Email
{
    public interface IEmailConfigurationRepository
    {
        Task<EmailConfiguration> SaveAsync(EmailConfiguration entity, CancellationToken ct);
        Task<IEnumerable<EmailConfiguration>> GetAsync(long? id, Guid companyId, short? branchId, CancellationToken ct);
        Task<EmailConfiguration> UpdateAsync(long id, EmailConfigurationDto dto, int userId, CancellationToken ct);
        Task<bool> SoftDeleteAsync(long id, int userId, CancellationToken ct);
    }
}
