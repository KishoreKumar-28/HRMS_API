using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Pagination
{
    public interface IPaginatedRepository<TEntity>
    where TEntity : class
    {
        Task<PagedResult<TEntity>> GetPagedAsync(
            IQueryable<TEntity> query,
            int pageNo,
            int pageSize,
            CancellationToken ct);
    }
}
