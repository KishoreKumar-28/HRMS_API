using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IPersonalData
    {
        Task<IEnumerable<PersonalDatum>> GetPersonalDataListAsync(
              int? userId = null,
              int? personalId = null,
              bool? isActive = null,
              CancellationToken ct = default);

        Task<PersonalDatum?> GetByIdAsync(int personalId, CancellationToken ct = default);

        Task<bool> ExistsAsync(string officialEmail, int userId, CancellationToken ct = default);

        Task<int> AddAsync(PersonalDatum entity, CancellationToken ct = default);

        Task UpdateAsync(PersonalDatum entity, CancellationToken ct = default);

        IQueryable<PersonalDatum> GetPersonalDataQueryable(
    string? searchText,
    int? userId,
    int? personalId,
    bool? isActive);

        Task<IEnumerable<PersonalDatum>> GetByUserIdAsync(int userId, CancellationToken ct = default);
        Task<bool> ExistsContactNumberAsync(string contactNumber, Guid companyId, CancellationToken ct = default);
        Task<bool> ExcludeContactNumberAsync(string contactNumber, Guid companyId, int userId, CancellationToken ct = default);
    }
}
