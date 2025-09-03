
using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Masters
{
    public interface IMasterService
    {

        Task<IEnumerable<Role>> GetRolesAsync(short? id, string? name);
        Task AddRoleAsync(string roleName);
        Task<bool> UpdateRoleAsync(short id, string roleName);
        Task<bool> DeleteRoleAsync(short id);
        Task<IEnumerable<Country>> GetCountriesAsync(short? id, string? name);
        Task AddCountryAsync(string countryName);
        Task<bool> UpdateCountryAsync(short id, string countryName);
        Task<bool> DeleteCountryAsync(short id);
        Task<IEnumerable<State>> GetStatesAsync(short? id, string? name);
        Task AddStateAsync(string stateName);
        Task<bool> UpdateStateAsync(short id, string stateName);
        Task<bool> DeleteStateAsync(short id);
        Task<IEnumerable<City>> GetCitiesAsync(short? id, string? name);
        Task AddCityAsync(string cityName);
        Task<bool> UpdateCityAsync(short id, string cityName);
        Task<bool> DeleteCityAsync(short id);
    }
}
