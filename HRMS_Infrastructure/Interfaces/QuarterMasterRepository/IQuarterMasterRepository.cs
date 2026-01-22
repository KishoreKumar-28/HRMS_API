using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.QuarterMasterRepository
{
    public interface IQuarterMasterRepository
    {
        Task AddQuarter(QuarterMaster quarter, int userId, Guid companyId, CancellationToken cancellationToken = default);
        Task UpdateQuarter(QuarterMaster quarter, int userId, Guid companyId, CancellationToken cancellationToken = default);
        Task DeleteQuarter(QuarterMaster quarter, int userId, Guid companyId, CancellationToken cancellationToken = default);
        Task<QuarterMaster?> GetQuarterById(int qId, CancellationToken cancellationToken = default);
        Task<(IEnumerable<QuarterMaster> Quarters, int TotalCount)> GetQuarters(Guid? companyId = null, int? qId = null, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default);
        Task<bool> QuarterExists(string title, Guid companyId, CancellationToken cancellationToken = default);
        Task AddQuartersAsync(List<QuarterMaster> quarters, CancellationToken ct = default);
    }
}
