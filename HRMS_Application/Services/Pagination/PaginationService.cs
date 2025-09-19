using HRMS_Application.Interfaces.Pagination;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.Pagination;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Pagination
{
    public class PaginationService : IPaginationService
    {
        private readonly IPaginatedRepository<object> _repo;

        public PaginationService(IPaginatedRepository<object> repo)
        {
            _repo = repo;
        }

        public async Task<PagedResult<TDto>> PaginateAsync<TEntity, TDto>(
            IQueryable<TEntity> query,
            int pageNo,
            int pageSize,
            Func<TEntity, TDto> map,
            CancellationToken ct) where TEntity : class
        {
            var totalCount = await query.CountAsync(ct);

            var items = await query
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var mapped = items.Select(map);

            return new PagedResult<TDto>
            {
                Items = mapped,
                TotalCount = totalCount,
                PageNo = pageNo,
                PageSize = pageSize
            };
        }
    }

}
