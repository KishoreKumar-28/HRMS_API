using HRMS_Domain.Models.DTOs.QuarterMaster;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.QuarterMasterService
{
    public interface IQuarterMasterService
    {
        Task AddQuarter(QuarterMasterDto dto, int userId, Guid companyId, CancellationToken cancellationToken = default);
        Task UpdateQuarter(QuarterMasterDto dto, int userId, Guid companyId, CancellationToken cancellationToken = default);
        Task DeleteQuarter(int qId, int userId, Guid companyId, CancellationToken cancellationToken = default);
        Task<PagedResult<QuarterMasterGetDto>> GetQuarters(Guid? companyId = null, int? qId = null, int pageNo = 1, int pageSize = 10, CancellationToken cancellationToken = default);
        Task<IEnumerable<GoalDropdownDto>> GetGoalsDropdownAsync(
            Guid companyId,
            int? qId,    
            CancellationToken ct = default);
        Task<IEnumerable<ReviewDropdownDto>> GetReviewsDropdownAsync(
            Guid companyId,
            int? qId,
            CancellationToken ct = default);
    }
}
