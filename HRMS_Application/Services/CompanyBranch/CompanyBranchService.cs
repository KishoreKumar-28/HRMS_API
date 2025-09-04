using HRMS_Application.Interfaces.CompanyBranch;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.CompanyBranchRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.CompanyBranch
{
    public class CompanyBranchService : ICompanyBranchService
    {
        private readonly ICompanyBranchRepository _repository;

        public CompanyBranchService(ICompanyBranchRepository repository)
        {
            _repository = repository;
        }

        public async Task AddBranch(short companyId, string branchName, int userId)
        {
            if(companyId <= 0 || string.IsNullOrEmpty(branchName))
            {
                throw new ArgumentException("Invalid branch data.");
            }

            await _repository.AddBranch(companyId, branchName, userId);
        }

        public async Task DeleteBranch(short branchId, int userId)
        {
            await _repository.DeleteBranch(branchId, userId);
        }

        public async Task<IEnumerable<Branch>> GetBranches(short? companyId = null, short? branchId = null)
        {
            return await _repository.GetBranches(companyId, branchId);
        }

        public async Task UpdateBranch(short branchId, short companyId, string branchName, int userId)
        {
            if(branchId <= 0 || companyId <= 0 || string.IsNullOrEmpty(branchName))
            {
                throw new ArgumentException("Invalid branch data.");
            }

            await _repository.UpdateBranch(branchId, companyId, branchName, userId);
        }      
    }
}
