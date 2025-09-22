using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Pagination;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Pagination
{
    public class PaginatedRepository<TEntity> : IPaginatedRepository<TEntity>
      where TEntity : class
    {
        public async Task<PagedResult<TEntity>> GetPagedAsync(
            IQueryable<TEntity> query,
            int pageNo,
            int pageSize,
            CancellationToken ct)
        {
            var totalCount = await query.CountAsync(ct);

            var items = await query
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<TEntity>
            {
                Items = items,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }
    }

}
