using HRMS_Domain.Models.DTOs.Companies;
using HRMS_Domain.Models.DTOs.Company;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.CompanyBranchWithAddress
{
    public interface ICompanyBranchWithAddressService
    {      
        Task AddBranchWithAddressAsync(BranchAddressDto addressDto, int userId, CancellationToken ct = default);
        Task<PagedResult<BranchGetDto>> GetBranchesAsync(
            Guid? companyId = null,
            short? branchId = null,
            string? searchTerm = null,
            int pageNo = 1,
            int pageSize = 10,
            CancellationToken ct = default);
        Task UpdateBranchWithAddressAsync(
            BranchAddressDto addressDto,
            int userId,
            CancellationToken ct = default);
        Task DeleteBranchAsync(short branchId, int userId, CancellationToken ct = default);
    }
}
