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
        // Service
        public async Task<IEnumerable<Role>> GetRolesAsync(short? id, string? name)
        {
            return await _masterRepository.GetRolesAsync(id, name);
        }

        public async Task AddRoleAsync(string roleName, int userId)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                throw new ArgumentException("RoleName cannot be null or empty", nameof(roleName));

            await _masterRepository.AddRoleAsync(roleName, userId);
        }

        public async Task<bool> UpdateRoleAsync(short id, string roleName, int userId)
        {
            return await _masterRepository.UpdateRoleAsync(id, roleName, userId);
        }

        public async Task<bool> DeleteRoleAsync(short id, int userId)
        {
            return await _masterRepository.DeleteRoleAsync(id, userId);
        }

        public async Task<IEnumerable<Country>> GetCountriesAsync(short? id, string? name)
        {
            return await _masterRepository.GetCountriesAsync(id, name);
        }

        public async Task AddCountryAsync(string countryName, int userId)
        {
            if (string.IsNullOrWhiteSpace(countryName))
                throw new ArgumentException("CountryName cannot be null or empty", nameof(countryName));

            await _masterRepository.AddCountryAsync(countryName, userId);
        }

        public async Task<bool> UpdateCountryAsync(short id, string countryName, int userId)
        {
            return await _masterRepository.UpdateCountryAsync(id, countryName, userId);
        }

        public async Task<bool> DeleteCountryAsync(short id, int userId)
        {
            return await _masterRepository.DeleteCountryAsync(id, userId);
        }

        public async Task<IEnumerable<State>> GetStatesAsync(short? id, string? name)
        {
            return await _masterRepository.GetStatesAsync(id, name);
        }

        public async Task AddStateAsync(string stateName, int userId)
        {
            await _masterRepository.AddStateAsync(stateName, userId);
        }

        public async Task<bool> UpdateStateAsync(short id, string stateName, int userId)
        {
            return await _masterRepository.UpdateStateAsync(id, stateName, userId);
        }

        public async Task<bool> DeleteStateAsync(short id, int userId)
        {
            return await _masterRepository.DeleteStateAsync(id, userId);
        }

        public async Task<IEnumerable<City>> GetCitiesAsync(short? id, string? name)
        {
            return await _masterRepository.GetCitiesAsync(id, name);
        }

        public async Task AddCityAsync(string cityName, int userId)
        {
            await _masterRepository.AddCityAsync(cityName, userId);
        }

        public async Task<bool> UpdateCityAsync(short id, string cityName, int userId)
        {
            return await _masterRepository.UpdateCityAsync(id, cityName, userId);
        }

        public async Task<bool> DeleteCityAsync(short id, int userId)
        {
            return await _masterRepository.DeleteCityAsync(id, userId);
        }

        public async Task<IEnumerable<Department>> GetDepartmentsAsync(short? id, string? name)
        {
            return await _masterRepository.GetDepartmentsAsync(id, name);
        }

        public async Task AddDepartmentAsync(string departmentName, int userId)
        {
            await _masterRepository.AddDepartmentAsync(departmentName, userId);
        }

        public async Task<bool> UpdateDepartmentAsync(short id, string departmentName, int userId)
        {
            return await _masterRepository.UpdateDepartmentAsync(id, departmentName, userId);
        }

        public async Task<bool> DeleteDepartmentAsync(short id, int userId)
        {
            return await _masterRepository.DeleteDepartmentAsync(id, userId);
        }

        public async Task<IEnumerable<Designation>> GetDesignationsAsync(short? id, string? name)
        {
            return await _masterRepository.GetDesignationsAsync(id, name);
        }

        public async Task AddDesignationAsync(string designationName, int userId)
        {
            await _masterRepository.AddDesignationAsync(designationName, userId);
        }

        public async Task<bool> UpdateDesignationAsync(short id, string designationName, int userId)
        {
            return await _masterRepository.UpdateDesignationAsync(id, designationName, userId);
        }

        public async Task<bool> DeleteDesignationAsync(short id, int userId)
        {
            return await _masterRepository.DeleteDesignationAsync(id, userId);
        }

        public async Task<IEnumerable<Language>> GetLanguagesAsync(short? id, string? name)
        {
            return await _masterRepository.GetLanguagesAsync(id, name);
        }

        public async Task AddLanguageAsync(string languageName, int userId)
        {
            await _masterRepository.AddLanguageAsync(languageName, userId);
        }

        public async Task<bool> UpdateLanguageAsync(short id, string languageName, int userId)
        {
            return await _masterRepository.UpdateLanguageAsync(id, languageName, userId);
        }

        public async Task<bool> DeleteLanguageAsync(short id, int userId)
        {
            return await _masterRepository.DeleteLanguageAsync(id, userId);
        }

        public async Task<IEnumerable<Team>> GetTeamsAsync(short? id, string? name)
        {
            return await _masterRepository.GetTeamsAsync(id, name);
        }

        public async Task AddTeamAsync(string teamName, int userId)
        {
            await _masterRepository.AddTeamAsync(teamName, userId);
        }

        public async Task<bool> UpdateTeamAsync(short id, string teamName, int userId)
        {
            return await _masterRepository.UpdateTeamAsync(id, teamName, userId);
        }

        public async Task<bool> DeleteTeamAsync(short id, int userId)
        {
            return await _masterRepository.DeleteTeamAsync(id, userId);
        }

        public async Task<IEnumerable<Shift>> GetShiftsAsync(int? id, string? name)
        {
            return await _masterRepository.GetShiftsAsync(id, name);
        }

        public async Task AddShiftAsync(string shiftName, decimal startTime, decimal endTime, int userId)
        {
            await _masterRepository.AddShiftAsync(shiftName, startTime, endTime, userId);
        }

        public async Task<bool> UpdateShiftAsync(int id, string shiftName, decimal startTime, decimal endTime, int userId)
        {
            return await _masterRepository.UpdateShiftAsync(id, shiftName, startTime, endTime, userId);
        }

        public async Task<bool> DeleteShiftAsync(int id, int userId)
        {
            return await _masterRepository.DeleteShiftAsync(id, userId);
        }


    }
}
