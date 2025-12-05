
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System.Collections.Generic;
using System.Threading.Tasks;
using static HRMS_Infrastructure.Repository.Masters.MasterRepo;

namespace HRMS_Application.Interfaces.Masters
{
    public interface IMasterService
    {

        Task<PagedResult<RoleDto>> GetRolesAsync(
      short? id,
      string? name,
      Guid companyId,
      string? sortOrder = "asc",
      int? pageNo = null,
      int? pageSize = null,
      CancellationToken ct = default);
        Task AddRoleAsync(string roleName, int userId, Guid companyId, bool isSuperAdmin, CancellationToken ct = default);
        Task<bool> UpdateRoleAsync(
    short id,
    string roleName,
    int userId,
    Guid? companyId,
    bool isSuperAdminUser,
    CancellationToken ct = default);
        Task<bool> DeleteRoleAsync(short id, int userId, CancellationToken ct = default);
        Task<PagedResult<CountryDto>> GetCountriesAsync(
      short? id,
      string? name,
      int? pageNo = null,
      int? pageSize = null,
      string? sortOrder = "asc",   // new parameter
      CancellationToken ct = default);

        Task AddCountryAsync(string countryName, int userId, CancellationToken ct = default);

        Task<bool> UpdateCountryAsync(short id, string countryName, int userId, CancellationToken ct = default);

        Task<bool> DeleteCountryAsync(short id, int userId, CancellationToken ct = default);
        Task<PagedResult<StateDto>> GetStatesAsync(
      short? id,
      string? name,
      short? countryId,
      int? pageNo = null,
      int? pageSize = null,
      string? sortOrder = "asc",
      CancellationToken ct = default);
        Task AddStateAsync(string stateName, int userId, short countryId, CancellationToken ct = default);
        Task<bool> UpdateStateAsync(short id, string stateName, short countryId, int userId, CancellationToken ct = default);
        Task<bool> DeleteStateAsync(short id, int userId, CancellationToken ct = default);
        Task<PagedResult<CityDto>> GetCitiesAsync(
     short? stateId = null,
     short? countryId = null,
     string? name = null,
     string? sortOrder = null, // optional
     int? pageNo = null,
     int? pageSize = null,
     CancellationToken ct = default);
        Task AddCityAsync(string cityName, short stateId, int userId, CancellationToken ct = default);
        Task<bool> UpdateCityAsync(short id, string cityName, short stateId, int userId, CancellationToken ct = default);
        Task<bool> DeleteCityAsync(short id, int userId, CancellationToken ct = default);
        Task<PagedResult<DepartmentDto>> GetDepartmentsAsync(
      Guid companyId,
      short? id,
      string? name,
      string sortOrder = "asc", // default ascending
      int? pageNo = null,
      int? pageSize = null,
      CancellationToken ct = default);

        Task AddDepartmentAsync(Guid companyId, string departmentName, int userId, CancellationToken ct = default);

        Task<bool> UpdateDepartmentAsync(Guid? companyId, short id, string departmentName, int userId, CancellationToken ct = default);

        Task<bool> DeleteDepartmentAsync(Guid? companyId, short id, int userId, CancellationToken ct = default);

        Task<PagedResult<DesignationDto>> GetDesignationsAsync(
     Guid companyId,
     short? id,
     string? name,
     string? sortOrder = null, // nullable
     int? pageNo = null,
     int? pageSize = null,
     CancellationToken ct = default);

            Task AddDesignationAsync(
                Guid companyId,
                string designationName,
                int userId,
                CancellationToken ct = default);

        Task<bool> UpdateDesignationAsync(
  short id,
  string designationName,
  int userId,
  Guid? companyId,
  bool isSuperAdmin,
  CancellationToken ct = default);

        Task<bool> DeleteDesignationAsync(
 short id,
 int userId,
 Guid? companyId,
 bool isSuperAdmin,
 CancellationToken ct = default);

        Task<PagedResult<LanguageDto>> GetLanguagesAsync(
       short? id,
       string? name,
       string? sortOrder = "asc",
       int? pageNo = null,
       int? pageSize = null,
       CancellationToken ct = default);
        Task AddLanguageAsync(string languageName, int userId, CancellationToken ct = default);
        Task<bool> UpdateLanguageAsync(short id, string languageName, int userId, CancellationToken ct = default);
        Task<bool> DeleteLanguageAsync(short id, int userId, CancellationToken ct = default);
        Task<PagedResult<TeamDto>> GetTeamsAsync(
      Guid companyId,
      short? id,
      string? name,
      short? departmentId,
      string? sortOrder = "asc",
      int? pageNo = null,
      int? pageSize = null,
      CancellationToken ct = default);

        Task AddTeamAsync(Guid companyId, string teamName, short departmentId, int userId, CancellationToken ct = default);

        Task<bool> UpdateTeamAsync(
      short id,
      string teamName,
      short departmentId,
      int userId,
      Guid? companyId,
      bool isSuperAdmin,
      CancellationToken ct = default);

        Task<bool> DeleteTeamAsync(
      short id,
      short departmentId,
      int userId,
      Guid? companyId,
      bool isSuperAdmin,
      CancellationToken ct = default);
        Task<PagedResult<ShiftDto>> GetShiftsAsync(
      Guid companyId,
      int? shiftId = null,
      string? Name = null,
      bool? isActive = null,
      string? sortOrder = "asc", // nullable, default ascending
      int? pageNo = null,
      int? pageSize = null,
      CancellationToken ct = default);
        Task<ShiftDto> CreateShiftAsync(ShiftInDto dto, int userId, Guid companyId, CancellationToken ct = default);
        Task<bool> UpdateShiftAsync(ShiftUpdateDto dto, int userIdFromToken, CancellationToken ct = default);
        Task<bool> DeleteShiftAsync(short shiftId, int deletedBy, CancellationToken ct = default);
        Task<PagedResult<AchievementTypeDto>> GetAchievementTypesAsync(
      int? id = null,
      string? name = null,
      int? pageNo = null,
      int? pageSize = null,
      string? sortOrder = "asc",   
      CancellationToken ct = default);
    Task AddAchievementTypeAsync(string typeName, int userId, CancellationToken ct = default);
    Task<bool> UpdateAchievementTypeAsync(int id, string typeName, int userId, CancellationToken ct = default);
    Task<bool> DeleteAchievementTypeAsync(int id, int userId, CancellationToken ct = default);
        Task<IEnumerable<GetMenuDto>> GetMenusAsync(int? id = null, CancellationToken ct = default);
        Task AddMenuAsync(MenuDto menuDto, int userId, CancellationToken ct = default);
        Task<bool> UpdateMenuAsync(int id, MenuDto menuDto, int userId, CancellationToken ct = default);
        Task<bool> DeleteMenuAsync(int id, int userId, CancellationToken ct = default);
        Task<IEnumerable<MenuTransactionResponseDto>> GetMenuTransactionsAsync(
    long? id = null,
    short? roleId = null,
    string? userRole = null,
    Guid? companyId = null,
    CancellationToken ct = default);
        Task AddMenuTransactionAsync(
    List<MenuTransactionInDto> dtos,
    int userId,
    Guid companyId,
    CancellationToken ct = default);
        Task<bool> UpdateMenuTransactionAsync(
         List<MenuTransactionInDto> dtos,
         int userId,
         Guid companyId,              
         CancellationToken ct = default);
        Task<bool> DeleteMenuTransactionsByRoleAsync(short roleId, int userId, Guid companyId, CancellationToken ct = default);
        Task<PagedResult<MasterMetaDto>> GetMasterMetaAsync(
   short? id = null,
   string? name = null,
   string? sortOrder = "asc",
   int? pageNo = null,
   int? pageSize = null,
   CancellationToken ct = default);
        Task AddMasterMetaAsync(MasterMetaInDto dto, int userId, CancellationToken ct = default);
        Task<bool> UpdateMasterMetaAsync(short id, MasterMetaInDto dto, int userId, CancellationToken ct = default);
        Task<bool> DeleteMasterMetaAsync(short id, int userId, CancellationToken ct = default);
        Task<PagedResult<ShiftTypeDto>> GetShiftTypesAsync(
        int? id = null,
        string? name = null,
        int? pageNo = null,
        int? pageSize = null,
        string? sortOrder = "asc",  // new parameter
        CancellationToken ct = default);
        Task AddShiftTypeAsync(string shiftTypeName, int userId, CancellationToken ct = default);
        Task<bool> UpdateShiftTypeAsync(int id, string shiftTypeName, int userId, CancellationToken ct = default);
        Task<bool> DeleteShiftTypeAsync(int id, int userId, CancellationToken ct = default);
        Task<IEnumerable<MenusDto>> GetMenusAsyncs(int? menuId, CancellationToken ct = default);
        Task<PagedResult<ApproveCheckListDto>> GetApproveCheckListsAsync(
            short? id, int? checkListId,
            string? name,
            Guid companyId,
            int? pageNo = null,
            int? pageSize = null,
            CancellationToken ct = default);

        Task AddApproveCheckListAsync(
           int checkListId,
            int userId,
            Guid companyId,
            CancellationToken ct = default);

        Task<bool> UpdateApproveCheckListAsync(
            short id,
            int checkListId,
            int userId,
            Guid companyId,
            CancellationToken ct = default);

        Task<bool> DeleteApproveCheckListAsync(
            short id,
            int userId,
            CancellationToken ct = default);
        Task<PagedResult<CheckList>> GetCheckListAsync(short? id, string? name, string? sortOrder = "asc", int? pageNo = null, int? pageSize = null, CancellationToken ct = default);
        Task<List<RoleMenuResponseDto>> GetRoleMenusAsync(Guid companyId, int? menuId, CancellationToken ct);
    }
}
