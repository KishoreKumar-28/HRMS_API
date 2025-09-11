using HRMS_Application.Interfaces.EmployeeBankInfoService;
using HRMS_Domain.Models.DTOs.EmployeeBank;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.EmployeeBankInfoRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.EmployeeBankInfoService
{
    public class EmployeeBankInfoService : IEmployeeBankInfoService
    {
        private readonly IEmployeeBankInfoRepository _employeeBankInfoRepository;
        public EmployeeBankInfoService(IEmployeeBankInfoRepository employeeBankInfoRepository)
        {
            _employeeBankInfoRepository = employeeBankInfoRepository;
        }

        public async Task AddEmployeeBankInfo(EmployeeBankInfoDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await _employeeBankInfoRepository.AddEmployeeBankInfo(dto, userId, cancellationToken);
        }

        public async Task DeleteEmployeeBankInfo(int bankInfoId, int userId, CancellationToken cancellationToken = default)
        {
            if(bankInfoId <= 0)
            {
                throw new ArgumentException("Invalid bankInfoId");
            }
            await _employeeBankInfoRepository.DeleteEmployeeBankInfo(bankInfoId, userId, cancellationToken);
        }

        public async Task<IEnumerable<EmployeeBankInfoGetDto>> GetEmployeeBankInfos(int userId, int? bankInfoId = null, CancellationToken cancellationToken = default)
        {
            return await _employeeBankInfoRepository.GetEmployeeBankInfos(userId, bankInfoId, cancellationToken);
        }

        public async Task<IEnumerable<EmployeeBankInfo>> GetEmployeeBanksByStatus(int? bankIndoId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            if(statusId <= 0)
            {
                throw new ArgumentException("Invalid statusId");
            }
            return await _employeeBankInfoRepository.GetEmployeeBanksByStatus(bankIndoId, statusId, userId, cancellationToken);
        }

        public async Task UpdateEmployeeBankInfo(EmployeeBankInfoDto dto, int userId, CancellationToken cancellationToken = default)
        {
            await _employeeBankInfoRepository.UpdateEmployeeBankInfo(dto, userId, cancellationToken);
        }

        public async Task UpdateEmployeeBankStatus(int bankInfoId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            if(bankInfoId <= 0)
            {
                throw new ArgumentException("Invalid bankInfoId");
            }
            await _employeeBankInfoRepository.UpdateEmployeeBankStatus(bankInfoId, statusId, userId, cancellationToken);
        }
    }
}
