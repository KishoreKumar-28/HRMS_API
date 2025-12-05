using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using Microsoft.EntityFrameworkCore.Storage;
using System.Threading.Tasks;
using static HRMS_Infrastructure.Repository.Masters.MasterRepo;


namespace HRMS_Infrastructure.Interfaces.Masters
{
    public interface IMasterRepo
    {
        Task<IEnumerable<Role>> GetRolesAsync(
        short? id,
        string? name,
        Guid companyId,
        string? sortOrder = "asc",
        CancellationToken ct = default);
        Task<Role?> GetRoleByIdAsync(short id, CancellationToken ct = default);
        Task<Role> AddRoleAsync(Role role, CancellationToken ct = default);
        Task UpdateRoleAsync(Role role, CancellationToken ct = default);
        Task DeleteRoleAsync(Role role, CancellationToken ct = default);
        Task<bool> IsRoleInUseAsync(short roleId, CancellationToken ct = default);
        Task<IEnumerable<Country>> GetCountriesAsync(
      short? id,
      string? name,
      string? sortOrder = "asc",  // new parameter
      CancellationToken ct = default);
        Task<Country?> GetCountryByIdAsync(short id, CancellationToken ct = default);
        Task<Country> AddCountryAsync(Country country, CancellationToken ct = default);
        Task UpdateCountryAsync(Country country, CancellationToken ct = default);
        Task DeleteCountryAsync(Country country, CancellationToken ct = default);
        Task<bool> IsCountryInUseAsync(short countryId, CancellationToken ct = default);
        Task<IEnumerable<State>> GetStatesAsync(
        short? id,
        string? name,
        short? countryId,
        string? sortOrder = "asc",
        CancellationToken ct = default);
        Task<State?> GetStateByIdAsync(short id, CancellationToken ct = default);
        Task<State> AddStateAsync(State state, CancellationToken ct = default);
        Task UpdateStateAsync(State state, CancellationToken ct = default);
        Task DeleteStateAsync(State state, CancellationToken ct = default);
        Task<bool> IsStateInUseAsync(short stateId, CancellationToken ct = default);
        Task<IEnumerable<City>> GetCitiesAsync(
     short? stateId,
     string? name,
     string? sortOrder = null, // optional
     CancellationToken ct = default);
        Task<City?> GetCityByIdAsync(short id, CancellationToken ct = default);
        Task<City> AddCityAsync(City city, CancellationToken ct = default);
        Task UpdateCityAsync(City city, CancellationToken ct = default);
        Task DeleteCityAsync(City city, CancellationToken ct = default);
        Task<bool> IsCityInUseAsync(short cityId, CancellationToken ct = default);
        Task<IEnumerable<Department>> GetDepartmentsAsync(
      short? id,
      string? name,
      string sortOrder = "asc",  
      CancellationToken ct = default);

        Task<Department?> GetDepartmentByIdAsync(short id, CancellationToken ct = default);

        Task<Department> AddDepartmentAsync(Department department, CancellationToken ct = default);

        Task UpdateDepartmentAsync(Department department, CancellationToken ct = default);

        Task DeleteDepartmentAsync(Department department, CancellationToken ct = default);
        Task<bool> IsDepartmentUsedInUsersAsync(short departmentId, CancellationToken ct = default);
        Task<IEnumerable<Designation>> GetDesignationsAsync(
     short? id,
     string? name,
     string? sortOrder = null,   // nullable
     CancellationToken ct = default);

        Task<Designation?> GetDesignationByIdAsync(short id, CancellationToken ct = default);

        Task<Designation> AddDesignationAsync(Designation designation, CancellationToken ct = default);

        Task UpdateDesignationAsync(Designation designation, CancellationToken ct = default);

        Task DeleteDesignationAsync(Designation designation, CancellationToken ct = default);
        Task<bool> IsDesignationUsedAsync(short designationId, CancellationToken ct = default);
        Task<IEnumerable<Language>> GetLanguagesAsync(
      short? id,
      string? name,
      string? sortOrder = "asc", // nullable, default ascending
      CancellationToken ct = default);
        Task<Language?> GetLanguageByIdAsync(short id, CancellationToken ct = default);
        Task<Language> AddLanguageAsync(Language language, CancellationToken ct = default);
        Task UpdateLanguageAsync(Language language, CancellationToken ct = default);
        Task DeleteLanguageAsync(Language language, CancellationToken ct = default);
        Task<bool> IsLanguageReferencedAsync(short languageId, CancellationToken ct = default);
        Task<IEnumerable<Team>> GetTeamsAsync(
      short? id,
      string? name,
      short? departmentId,
      string? sortOrder = "asc",   // nullable, default ascending
      CancellationToken ct = default);
        Task<Team?> GetTeamByIdAsync(short id, CancellationToken ct = default);
        Task<Team> AddTeamAsync(Team team, CancellationToken ct = default);
        Task UpdateTeamAsync(Team team, CancellationToken ct = default);
        Task DeleteTeamAsync(Team team, CancellationToken ct = default);
        Task<bool> IsTeamReferencedAsync(short teamId, CancellationToken ct = default);
        Task<IEnumerable<Shift>> GetShiftsAsync(
       int? shiftId,
       string? Name,
       Guid companyId,
       string? sortOrder = "asc", // nullable, default ascending
       CancellationToken ct = default);
        Task<Shift?> GetShiftByIdAsync(short shiftId, CancellationToken ct = default);
        Task<Shift> AddShiftAsync(Shift shift, CancellationToken ct = default);
     
        Task UpdateShiftAsync(Shift shift, CancellationToken ct = default);
        Task DeleteShiftAsync(Shift shift, CancellationToken ct = default);
        Task<bool> IsShiftReferencedAsync(short shiftId, CancellationToken ct = default);
        Task<IEnumerable<AchievementType>> GetAchievementTypesAsync(
      int? id = null,
      string? typeName = null,
      string? sortOrder = "asc",
      CancellationToken ct = default);
        Task<AchievementType?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<AchievementType> AddAsync(AchievementType entity, CancellationToken ct = default);
        Task UpdateAsync(AchievementType entity, CancellationToken ct = default);
        Task DeleteAsync(AchievementType entity, CancellationToken ct = default);
        Task<bool> IsAchievementTypeInUseAsync(int achievementTypeId, CancellationToken ct = default);
        Task<IEnumerable<Menu>> GetMenusAsync(int? id = null, CancellationToken ct = default);
        Task<Menu?> GetByMenuIdAsync(int id, CancellationToken ct = default);
        Task AddAsync(Menu entity, CancellationToken ct = default);
        Task UpdateAsync(Menu entity, CancellationToken ct = default);
        Task DeleteAsync(Menu entity, CancellationToken ct = default); // soft delete handled in service
        Task<IEnumerable<MenuTransaction>> GetMenuTransactionsAsync(
    long? id = null,
    short? roleId = null,
    Guid? companyId = null,
    bool isSuperAdmin = false,
    CancellationToken ct = default);
        Task<IEnumerable<GetMenusDto>> GetMenusByIdsAsync(IEnumerable<int> menuIds, CancellationToken ct = default);
        Task<MenuTransaction> AddAsync(MenuTransaction entity, CancellationToken ct = default);
        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default);
        Task UpdateAsync(MenuTransaction entity, CancellationToken ct = default);
        Task DeleteAsync(MenuTransaction entity, CancellationToken ct = default);
        Task<MasterMetum?> GetByMasterIdAsync(short id, CancellationToken ct = default);
        Task<IEnumerable<MasterMetum>> GetMasterMetaAsync(
       short? id = null,
       string? name = null,
       string? sortOrder = "asc",
       CancellationToken ct = default);
        Task AddAsync(MasterMetum entity, CancellationToken ct = default);
        Task UpdateAsync(MasterMetum entity, CancellationToken ct = default);
        Task DeleteAsync(MasterMetum entity, CancellationToken ct = default); // soft delete entity passed
        Task<IEnumerable<ShiftType>> GetShiftTypesAsync(
      int? id,
      string? name,
      string? sortOrder = "asc",  // new optional parameter
      CancellationToken ct = default);
        Task<ShiftType?> GetByshiftIdAsync(int id, CancellationToken ct = default);
        Task AddAsync(ShiftType entity, CancellationToken ct = default);
        Task UpdateAsync(ShiftType entity, CancellationToken ct = default);
        Task DeleteAsync(ShiftType entity, CancellationToken ct = default);
        Task<IEnumerable<Shift>> GetShiftsByShiftTypeIdAsync(int shiftTypeId, CancellationToken ct = default);// soft delete handled in service
        //Task<IEnumerable<ApproveCheckList>> GetApproveCheckListsAsync(
        //    short? id, int? checkListId,
        //    string? name,
        //    Guid companyId,
        //    CancellationToken ct = default);
        Task<ApproveCheckList?> GetApproveCheckListByIdAsync(
            short id,
            CancellationToken ct = default);
        Task<ApproveCheckList> AddApproveCheckListAsync(
            ApproveCheckList checkList,
            CancellationToken ct = default);
        Task UpdateApproveCheckListAsync(
            ApproveCheckList checkList,
            CancellationToken ct = default);
        Task DeleteApproveCheckListAsync(
            ApproveCheckList checkList,
            CancellationToken ct = default);
        Task<IEnumerable<ApproveCheckListDto>> GetApproveCheckListsAsync(short? id, int? checkListId, string? name, Guid companyId, CancellationToken ct = default);
        Task<IEnumerable<CheckList>> GetCheckListAsync(short? id, string? name, string? sortOrder = "asc", CancellationToken ct = default);
        Task<List<Role>> GetRolesAsync(Guid companyId, CancellationToken ct);
        Task<List<Menu>> GetMenuTreeByMenuIdAsync(int menuId, CancellationToken ct);
        Task<List<MenuTransaction>> GetMenuTransactionsAsync(int roleId, Guid companyId, CancellationToken ct);
        Task<List<Menu>> GetAllActiveMenusWithTreeAsync(CancellationToken ct);
    }
}
