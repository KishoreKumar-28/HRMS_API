using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IMaritalData
    {
        Task<IEnumerable<MaritalDatum>> GetListAsync(int? userId = null, int? maritalInfoId = null, bool? isActive = null, CancellationToken ct = default);
        Task<MaritalDatum?> GetByIdAsync(int maritalInfoId, CancellationToken ct = default);
        Task AddAsync(MaritalDatum entity, CancellationToken ct = default);
        Task UpdateAsync(MaritalDatum entity, CancellationToken ct = default);
        IQueryable<MaritalDatum> GetMaritalDataQueryable(string? searchText, int? userId, int? maritalInfoId, bool? isActive);
        Task<bool> MaritalDuplicateExistsAsync(int userId, CancellationToken ct = default);
    }
}
