using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Masters;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Masters
{
    public class MasterService : IMasterService
    {
        private readonly IMasterRepo _masterRepository;

        public MasterService(IMasterRepo roleRepository)
        {
            _masterRepository = roleRepository;
        }
        public async Task<IEnumerable<Role>> GetRolesAsync(short? id, string? name)
        {
            return await _masterRepository.GetRolesAsync(id, name);
        }

        public async Task AddRoleAsync(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                throw new ArgumentException("RoleName cannot be null or empty", nameof(roleName));
            await _masterRepository.AddRoleAsync(roleName);
        }
        // Service
        public async Task<bool> UpdateRoleAsync(short id, string roleName)
        {
            return await _masterRepository.UpdateRoleAsync(id, roleName);
        }

        public async Task<bool> DeleteRoleAsync(short id)
        {
            return await _masterRepository.DeleteRoleAsync(id);
        }
        public async Task<IEnumerable<Country>> GetCountriesAsync(short? id, string? name)
        {
            return await _masterRepository.GetCountriesAsync(id, name);
        }

        public async Task AddCountryAsync(string countryName)
        {
            if (string.IsNullOrWhiteSpace(countryName))
                throw new ArgumentException("CountryName cannot be null or empty", nameof(countryName));

            await _masterRepository.AddCountryAsync(countryName);
        }

        public async Task<bool> UpdateCountryAsync(short id, string countryName)
        {
            return await _masterRepository.UpdateCountryAsync(id, countryName);
        }

        public async Task<bool> DeleteCountryAsync(short id)
        {
            return await _masterRepository.DeleteCountryAsync(id);
        }
        public async Task<IEnumerable<State>> GetStatesAsync(short? id, string? name)
        {
            return await _masterRepository.GetStatesAsync(id, name);
        }

        public async Task AddStateAsync(string stateName)
        {
           

            await _masterRepository.AddStateAsync(stateName);
        }

        public async Task<bool> UpdateStateAsync(short id, string stateName)
        {
            

            return await _masterRepository.UpdateStateAsync(id, stateName);
        }

        public async Task<bool> DeleteStateAsync(short id)
        {
          

            return await _masterRepository.DeleteStateAsync(id);
        }
        public async Task<IEnumerable<City>> GetCitiesAsync(short? id, string? name)
        {
            return await _masterRepository.GetCitiesAsync(id, name);
        }

        public async Task AddCityAsync(string cityName)
        {
            await _masterRepository.AddCityAsync(cityName);
        }

        public async Task<bool> UpdateCityAsync(short id, string cityName)
        {
            return await _masterRepository.UpdateCityAsync(id, cityName);
        }

        public async Task<bool> DeleteCityAsync(short id)
        {
            return await _masterRepository.DeleteCityAsync(id);
        }

    }
}
