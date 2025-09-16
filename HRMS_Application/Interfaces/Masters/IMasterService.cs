
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;
using static HRMS_Infrastructure.Repository.Masters.MasterRepo;

namespace HRMS_Application.Interfaces.Masters
{
    public interface IMasterService
    {

        Task<IEnumerable<RoleDto>> GetRolesAsync(short? id, string? name, Guid companyId, CancellationToken ct = default);
        Task AddRoleAsync(string roleName, int userId, Guid companyId, CancellationToken ct = default);
        Task<bool> UpdateRoleAsync(short id, string roleName, int userId, Guid companyId, CancellationToken ct = default);
        Task<bool> DeleteRoleAsync(short id, int userId, CancellationToken ct = default);
        Task<IEnumerable<Country>> GetCountriesAsync(short? id, string? name, CancellationToken ct = default);

        Task AddCountryAsync(string countryName, int userId, CancellationToken ct = default);

        Task<bool> UpdateCountryAsync(short id, string countryName, int userId, CancellationToken ct = default);

        Task<bool> DeleteCountryAsync(short id, int userId, CancellationToken ct = default);
        Task<IEnumerable<State>> GetStatesAsync(short? id, string? name, CancellationToken ct = default);
        Task AddStateAsync(string stateName, int userId, CancellationToken ct = default);
        Task<bool> UpdateStateAsync(short id, string stateName, int userId, CancellationToken ct = default);
        Task<bool> DeleteStateAsync(short id, int userId, CancellationToken ct = default);
        Task<IEnumerable<City>> GetCitiesAsync(short? id, string? name, CancellationToken ct = default);
        Task AddCityAsync(string cityName, int userId, CancellationToken ct = default);
        Task<bool> UpdateCityAsync(short id, string cityName, int userId, CancellationToken ct = default);
        Task<bool> DeleteCityAsync(short id, int userId, CancellationToken ct = default);
        Task<IEnumerable<Department>> GetDepartmentsAsync(Guid companyId, short? id, string? name, CancellationToken ct = default);

        Task AddDepartmentAsync(Guid companyId, string departmentName, int userId, CancellationToken ct = default);

        Task<bool> UpdateDepartmentAsync(Guid companyId, short id, string departmentName, int userId, CancellationToken ct = default);

        Task<bool> DeleteDepartmentAsync(Guid companyId, short id, int userId, CancellationToken ct = default);
        
            Task<IEnumerable<Designation>> GetDesignationsAsync(
                Guid companyId,
                short? id,
                string? name,
                CancellationToken ct = default);

            Task AddDesignationAsync(
                Guid companyId,
                string designationName,
                int userId,
                CancellationToken ct = default);

            Task<bool> UpdateDesignationAsync(
                Guid companyId,
                short id,
                string designationName,
                int userId,
                CancellationToken ct = default);

            Task<bool> DeleteDesignationAsync(
                Guid companyId,
                short id,
                int userId,
                CancellationToken ct = default);
      
        Task<IEnumerable<Language>> GetLanguagesAsync(short? id, string? name, CancellationToken ct = default);
        Task AddLanguageAsync(string languageName, int userId, CancellationToken ct = default);
        Task<bool> UpdateLanguageAsync(short id, string languageName, int userId, CancellationToken ct = default);
        Task<bool> DeleteLanguageAsync(short id, int userId, CancellationToken ct = default);
        Task<IEnumerable<Team>> GetTeamsAsync(Guid companyId, short? id, string? name, CancellationToken ct = default);

        Task AddTeamAsync(Guid companyId, string teamName, int userId, CancellationToken ct = default);

        Task<bool> UpdateTeamAsync(Guid companyId, short id, string teamName, int userId, CancellationToken ct = default);

        Task<bool> DeleteTeamAsync(Guid companyId, short id, int userId, CancellationToken ct = default);
        Task<IEnumerable<ShiftDto>> GetShiftsAsync(int? shiftId = null, bool? isActive = null, CancellationToken ct = default);
        Task<bool> CreateShiftAsync(ShiftInDto dto, int userIdFromToken, CancellationToken ct = default);
        Task<bool> UpdateShiftAsync(ShiftUpdateDto dto, int userIdFromToken, CancellationToken ct = default);
        Task<bool> DeleteShiftAsync(int shiftId, int deletedBy, string reasonText, CancellationToken ct = default);
       Task<IEnumerable<AchievementType>> GetAchievementTypesAsync(int? id, string? typeName, CancellationToken ct = default);
    Task AddAchievementTypeAsync(string typeName, int userId, CancellationToken ct = default);
    Task<bool> UpdateAchievementTypeAsync(int id, string typeName, int userId, CancellationToken ct = default);
    Task<bool> DeleteAchievementTypeAsync(int id, int userId, CancellationToken ct = default);
        Task<IEnumerable<GetMenuDto>> GetMenusAsync(int? id = null, CancellationToken ct = default);
        Task AddMenuAsync(MenuDto menuDto, int userId, CancellationToken ct = default);
        Task<bool> UpdateMenuAsync(int id, MenuDto menuDto, int userId, CancellationToken ct = default);
        Task<bool> DeleteMenuAsync(int id, int userId, CancellationToken ct = default);
        Task<IEnumerable<MenuTransactionDtos>> GetMenuTransactionsAsync(long? id = null, short? roleId = null, CancellationToken ct = default);
        Task AddMenuTransactionAsync(MenuTransactionDto dto, int userId, CancellationToken ct = default);
        Task<bool> UpdateMenuTransactionAsync(long id, MenuTransactionDto dto, int userId, CancellationToken ct = default);
        Task<bool> DeleteMenuTransactionAsync(long id, int userId, CancellationToken ct = default);
        Task<IEnumerable<MasterMetaDto>> GetMasterMetaAsync(short? id = null, string? name = null, CancellationToken ct = default);
        Task AddMasterMetaAsync(MasterMetaInDto dto, int userId, CancellationToken ct = default);
        Task<bool> UpdateMasterMetaAsync(short id, MasterMetaInDto dto, int userId, CancellationToken ct = default);
        Task<bool> DeleteMasterMetaAsync(short id, int userId, CancellationToken ct = default);
        Task<IEnumerable<ShiftType>> GetShiftTypesAsync(int? id = null, string? name = null, CancellationToken ct = default);
        Task AddShiftTypeAsync(string shiftTypeName, int userId, CancellationToken ct = default);
        Task<bool> UpdateShiftTypeAsync(int id, string shiftTypeName, int userId, CancellationToken ct = default);
        Task<bool> DeleteShiftTypeAsync(int id, int userId, CancellationToken ct = default);

    }
}
