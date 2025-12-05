using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserOnboarding
{
    public interface IPostofferEmployeeDocument
    {
        Task<long> AddAsync(PostofferEmployeeDocument entity, CancellationToken ct = default);
        Task<bool> ExistsAsync(long preofferCompanyDocId, int userId, CancellationToken ct = default);
        Task<PostofferEmployeeDocument?> GetByIdAsync(long postofferEmpDocId, CancellationToken ct = default);
        Task<IEnumerable<PostofferEmployeeDocument>> GetByUserIdAsync(int userId, CancellationToken ct = default);
        Task<IEnumerable<PostofferEmployeeDocument>> GetByUserWithDocumentsAsync(int userId, int docMasterId, CancellationToken ct = default);
        Task<IEnumerable<PostofferEmployeeDocument>> GetPostofferEmployeeDocumentsListAsync(int? userId = null, long? postofferEmpDocId = null, long? preofferCompanyDocId = null, bool? isActive = null, CancellationToken ct = default);
        IQueryable<PostofferEmployeeDocument> GetPostofferEmployeeDocumentsQueryable(string? searchText, int? userId, long? preofferCompanyDocId, bool? isActive);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
        Task UpdateAsync(PostofferEmployeeDocument entity, CancellationToken ct = default);
    }
}
