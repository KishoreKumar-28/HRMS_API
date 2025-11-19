using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.TalentAcquisition
{
    public interface IPreOfferMasterRepo
    {
        Task<IEnumerable<PreofferTemplate>> GetPreofferTemplatesAsync(short? id, Guid companyId, short? branchId, CancellationToken ct = default);
        Task<PreofferTemplate?> GetByIdAsync(short id, CancellationToken ct = default);
        Task<PreofferTemplate> AddAsync(PreofferTemplate template, CancellationToken ct = default);
        Task UpdateAsync(PreofferTemplate template, CancellationToken ct = default);
        Task DeleteAsync(PreofferTemplate template, CancellationToken ct = default);
        Task<PreofferTemplate?> GetActiveTemplateAsync(Guid companyId, short branchId, CancellationToken ct = default);// soft update
    }
}
