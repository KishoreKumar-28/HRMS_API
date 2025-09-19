using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Pagination
{
    public interface IPaginationService
    {
        Task<PagedResult<TDto>> PaginateAsync<TEntity, TDto>(
            IQueryable<TEntity> query,
            int pageNo,
            int pageSize,
            Func<TEntity, TDto> map,
            CancellationToken ct)
            where TEntity : class;
    }

}
