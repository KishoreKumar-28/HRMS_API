using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using System.Threading.Tasks;
using static HRMS_Infrastructure.Repository.Masters.MasterRepo;


namespace HRMS_Infrastructure.Interfaces.Masters
{
    public interface IMasterRepo
    {
        Task<IEnumerable<Role>> GetRolesAsync(short? id, string? name);
       Task AddRoleAsync(string roleName, int userId);
        Task<bool> UpdateRoleAsync(short id, string roleName, int userId);
        Task<bool> DeleteRoleAsync(short id, int userId);
        Task<IEnumerable<Country>> GetCountriesAsync(short? id, string? name);
        Task AddCountryAsync(string countryName, int userId);
        Task<bool> UpdateCountryAsync(short id, string countryName, int userId);
        Task<bool> DeleteCountryAsync(short id, int userId);
        Task<IEnumerable<State>> GetStatesAsync(short? id, string? name);
        Task AddStateAsync(string stateName, int userId);
        Task<bool> UpdateStateAsync(short id, string stateName, int userId);
        Task<bool> DeleteStateAsync(short id, int userId);
        Task AddCityAsync(string cityName, int userId);
        Task<bool> UpdateCityAsync(short id, string cityName, int userId);
        Task<bool> DeleteCityAsync(short id, int userId);
        Task<IEnumerable<City>> GetCitiesAsync(short? id, string? name);
        Task<IEnumerable<Department>> GetDepartmentsAsync(short? id, string? name);
        Task AddDepartmentAsync(string departmentName, int userId);
        Task<bool> UpdateDepartmentAsync(short id, string departmentName, int userId);
        Task<bool> DeleteDepartmentAsync(short id, int userId);
        Task<IEnumerable<Designation>> GetDesignationsAsync(short? id, string? name);
        Task AddDesignationAsync(string designationName, int userId);
        Task<bool> UpdateDesignationAsync(short id, string designationName, int userId);
        Task<bool> DeleteDesignationAsync(short id, int userId);
        Task<IEnumerable<Language>> GetLanguagesAsync(short? id, string? name);
        Task AddLanguageAsync(string languageName, int userId);
        Task<bool> UpdateLanguageAsync(short id, string languageName, int userId);
        Task<bool> DeleteLanguageAsync(short id, int userId);
        Task<IEnumerable<Team>> GetTeamsAsync(short? id, string? name);
        Task AddTeamAsync(string teamName, int userId);
        Task<bool> UpdateTeamAsync(short id, string teamName, int userId);
        Task<bool> DeleteTeamAsync(short id, int userId);
        Task<IEnumerable<ShiftDto>> GetShiftsAsync(
            int? shiftId = null,
            bool? isActive = null,
            CancellationToken ct = default);
        Task<bool> CreateShiftAsync(ShiftInDto dto, int userId, CancellationToken ct = default);
        Task<bool> UpdateShiftAsync(ShiftUpdateDto dto, int userId, CancellationToken ct = default);
        Task<bool> DeleteShiftAsync(int shiftId, int deletedBy, string reasonText, CancellationToken ct = default);
        Task<IEnumerable<AchievementType>> GetAchievementTypesAsync(int? id, string? typeName);
        Task AddAchievementTypeAsync(string typeName, int userId);
        Task<bool> UpdateAchievementTypeAsync(int id, string typeName, int userId);
        Task<bool> DeleteAchievementTypeAsync(int id, int userId);
        Task<IEnumerable<GetMenuDto>> GetMenusAsync(int? id);
        Task AddMenuAsync(MenuDto menuDto, int userId);
        Task<bool> UpdateMenuAsync(int id, MenuDto menuDto, int userId);
        Task<bool> DeleteMenuAsync(int id, int userId);
        Task<IEnumerable<MenuTransactionDtos>> GetMenuTransactionsAsync(long? id = null, short? roleId = null);
        Task AddMenuTransactionAsync(MenuTransactionDto dto, int userId);
        Task<bool> UpdateMenuTransactionAsync(long id, MenuTransactionDto dto, int userId);
        Task<bool> DeleteMenuTransactionAsync(long id, int userId);
        Task<IEnumerable<MasterMetum>> GetMasterMetaAsync(short? id, string? name);
        Task AddMasterMetaAsync(string masterName, int userId);
        Task<bool> UpdateMasterMetaAsync(short id, string masterName, int userId);
        Task<bool> DeleteMasterMetaAsync(short id, int userId);
        Task<IEnumerable<ShiftType>> GetShiftTypesAsync(int? id, string? name, CancellationToken ct = default);
        Task AddShiftTypeAsync(string shiftTypeName, int userId, CancellationToken ct = default);
        Task<bool> UpdateShiftTypeAsync(int id, string shiftTypeName, int userId, CancellationToken ct = default);
        Task<bool> DeleteShiftTypeAsync(int id, int userId, CancellationToken ct = default);

    }
}
