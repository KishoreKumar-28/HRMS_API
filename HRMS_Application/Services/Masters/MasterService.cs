using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Masters;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using static HRMS_Infrastructure.Repository.Masters.MasterRepo;

namespace HRMS_Application.Services.Masters
{
    public class MasterService : IMasterService
    {
        private readonly IMasterRepo _masterRepository;
        private readonly HRMSDbContext _context;
        public MasterService(IMasterRepo roleRepository, HRMSDbContext context)
        {
            _masterRepository = roleRepository;
            _context = context;
        }

        public async Task<IEnumerable<Role>> GetRolesAsync(short? id, string? name, CancellationToken ct = default)
        {
            return await _masterRepository.GetRolesAsync(id, name, ct);
        }

        public async Task AddRoleAsync(string roleName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                throw new ArgumentException("RoleName cannot be null or empty", nameof(roleName));

            var existingRoles = await _masterRepository.GetRolesAsync(null, roleName, ct);
            if (existingRoles.Any(r => r.RoleName.Equals(roleName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Role '{roleName}' already exists.");

            await _masterRepository.AddRoleAsync(roleName, userId, ct);
        }

        public async Task<bool> UpdateRoleAsync(short id, string roleName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                throw new ArgumentException("RoleName cannot be null or empty", nameof(roleName));

            var existingRoles = await _masterRepository.GetRolesAsync(null, roleName, ct);
            if (existingRoles.Any(r => r.RoleId != id && r.RoleName.Equals(roleName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Role '{roleName}' already exists.");

            var updated = await _masterRepository.UpdateRoleAsync(id, roleName, userId, ct);
            if (!updated)
                throw new InvalidOperationException($"Role with Id {id} not found for update.");

            return updated;
        }

        public async Task<bool> DeleteRoleAsync(short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var deleted = await _masterRepository.DeleteRoleAsync(id, userId, ct);
            if (!deleted)
                throw new InvalidOperationException($"Role with Id {id} not found for deletion.");

            return deleted;
        }


        public async Task<IEnumerable<Country>> GetCountriesAsync(short? id, string? name, CancellationToken ct = default)
        {
            return await _masterRepository.GetCountriesAsync(id, name, ct);
        }

        public async Task AddCountryAsync(string countryName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(countryName))
                throw new ArgumentException("CountryName cannot be null or empty", nameof(countryName));

            var existingCountries = await _masterRepository.GetCountriesAsync(null, countryName, ct);
            if (existingCountries.Any(c => c.CountryName.Equals(countryName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Country '{countryName}' already exists.");

            await _masterRepository.AddCountryAsync(countryName, userId, ct);
        }

        public async Task<bool> UpdateCountryAsync(short id, string countryName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(countryName))
                throw new ArgumentException("CountryName cannot be null or empty", nameof(countryName));

            var existingCountries = await _masterRepository.GetCountriesAsync(null, countryName, ct);
            if (existingCountries.Any(c => c.CountryId != id && c.CountryName.Equals(countryName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Country '{countryName}' already exists.");

            var updated = await _masterRepository.UpdateCountryAsync(id, countryName, userId, ct);
            if (!updated)
                throw new InvalidOperationException($"Country with Id {id} not found for update.");

            return updated;
        }

        public async Task<bool> DeleteCountryAsync(short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var deleted = await _masterRepository.DeleteCountryAsync(id, userId, ct);
            if (!deleted)
                throw new InvalidOperationException($"Country with Id {id} not found for deletion.");

            return deleted;
        }

        public async Task<IEnumerable<State>> GetStatesAsync(short? id, string? name, CancellationToken ct = default)
        {
            return await _masterRepository.GetStatesAsync(id, name, ct);
        }

        public async Task AddStateAsync(string stateName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(stateName))
                throw new ArgumentException("StateName cannot be null or empty", nameof(stateName));

            var existingStates = await _masterRepository.GetStatesAsync(null, stateName, ct);
            if (existingStates.Any(s => s.StateName.Equals(stateName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"State '{stateName}' already exists.");

            await _masterRepository.AddStateAsync(stateName, userId, ct);
        }

        public async Task<bool> UpdateStateAsync(short id, string stateName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(stateName))
                throw new ArgumentException("StateName cannot be null or empty", nameof(stateName));

            var existingStates = await _masterRepository.GetStatesAsync(null, stateName, ct);
            if (existingStates.Any(s => s.StateId != id && s.StateName.Equals(stateName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"State '{stateName}' already exists.");

            var updated = await _masterRepository.UpdateStateAsync(id, stateName, userId, ct);
            if (!updated)
                throw new InvalidOperationException($"State with Id {id} not found for update.");

            return updated;
        }

        public async Task<bool> DeleteStateAsync(short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var deleted = await _masterRepository.DeleteStateAsync(id, userId, ct);
            if (!deleted)
                throw new InvalidOperationException($"State with Id {id} not found for deletion.");

            return deleted;
        }

        public async Task<IEnumerable<City>> GetCitiesAsync(short? id, string? name, CancellationToken ct = default)
        {
            return await _masterRepository.GetCitiesAsync(id, name, ct);
        }

        public async Task AddCityAsync(string cityName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(cityName))
                throw new ArgumentException("CityName cannot be null or empty", nameof(cityName));

            var existingCities = await _masterRepository.GetCitiesAsync(null, cityName, ct);
            if (existingCities.Any(c => c.CityName.Equals(cityName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"City '{cityName}' already exists.");

            await _masterRepository.AddCityAsync(cityName, userId, ct);
        }

        public async Task<bool> UpdateCityAsync(short id, string cityName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(cityName))
                throw new ArgumentException("CityName cannot be null or empty", nameof(cityName));

            var existingCities = await _masterRepository.GetCitiesAsync(null, cityName, ct);
            if (existingCities.Any(c => c.CityId != id && c.CityName.Equals(cityName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"City '{cityName}' already exists.");

            var updated = await _masterRepository.UpdateCityAsync(id, cityName, userId, ct);
            if (!updated)
                throw new InvalidOperationException($"City with Id {id} not found for update.");

            return updated;
        }

        public async Task<bool> DeleteCityAsync(short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var deleted = await _masterRepository.DeleteCityAsync(id, userId, ct);
            if (!deleted)
                throw new InvalidOperationException($"City with Id {id} not found for deletion.");

            return deleted;
        }
        public async Task<IEnumerable<Department>> GetDepartmentsAsync(short? id, string? name, CancellationToken ct = default)
        {
            return await _masterRepository.GetDepartmentsAsync(id, name, ct);
        }

        public async Task AddDepartmentAsync(string departmentName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(departmentName))
                throw new ArgumentException("DepartmentName cannot be null or empty", nameof(departmentName));

            var existingDepartments = await _masterRepository.GetDepartmentsAsync(null, departmentName, ct);
            if (existingDepartments.Any(d => d.DepartmentName.Equals(departmentName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Department '{departmentName}' already exists.");

            await _masterRepository.AddDepartmentAsync(departmentName, userId, ct);
        }

        public async Task<bool> UpdateDepartmentAsync(short id, string departmentName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(departmentName))
                throw new ArgumentException("DepartmentName cannot be null or empty", nameof(departmentName));

            var existingDepartments = await _masterRepository.GetDepartmentsAsync(null, departmentName, ct);
            if (existingDepartments.Any(d => d.DepartmentId != id && d.DepartmentName.Equals(departmentName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Department '{departmentName}' already exists.");

            var updated = await _masterRepository.UpdateDepartmentAsync(id, departmentName, userId, ct);
            if (!updated)
                throw new InvalidOperationException($"Department with Id {id} not found for update.");

            return updated;
        }

        public async Task<bool> DeleteDepartmentAsync(short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var deleted = await _masterRepository.DeleteDepartmentAsync(id, userId, ct);
            if (!deleted)
                throw new InvalidOperationException($"Department with Id {id} not found for deletion.");

            return deleted;
        }

        public async Task<IEnumerable<Designation>> GetDesignationsAsync(short? id, string? name, CancellationToken ct = default)
        {
            return await _masterRepository.GetDesignationsAsync(id, name, ct);
        }

        public async Task AddDesignationAsync(string designationName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(designationName))
                throw new ArgumentException("DesignationName cannot be null or empty", nameof(designationName));

            var existingDesignations = await _masterRepository.GetDesignationsAsync(null, designationName, ct);
            if (existingDesignations.Any(d => d.DesignationName.Equals(designationName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Designation '{designationName}' already exists.");

            await _masterRepository.AddDesignationAsync(designationName, userId, ct);
        }

        public async Task<bool> UpdateDesignationAsync(short id, string designationName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(designationName))
                throw new ArgumentException("DesignationName cannot be null or empty", nameof(designationName));

            var existingDesignations = await _masterRepository.GetDesignationsAsync(null, designationName, ct);
            if (existingDesignations.Any(d => d.DesignationId != id && d.DesignationName.Equals(designationName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Designation '{designationName}' already exists.");

            var updated = await _masterRepository.UpdateDesignationAsync(id, designationName, userId, ct);
            if (!updated)
                throw new InvalidOperationException($"Designation with Id {id} not found for update.");

            return updated;
        }

        public async Task<bool> DeleteDesignationAsync(short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var deleted = await _masterRepository.DeleteDesignationAsync(id, userId, ct);
            if (!deleted)
                throw new InvalidOperationException($"Designation with Id {id} not found for deletion.");

            return deleted;
        }


        public async Task<IEnumerable<Language>> GetLanguagesAsync(short? id, string? name, CancellationToken ct = default)
        {
            return await _masterRepository.GetLanguagesAsync(id, name, ct);
        }

        public async Task AddLanguageAsync(string languageName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(languageName))
                throw new ArgumentException("LanguageName cannot be null or empty", nameof(languageName));

            var existingLanguages = await _masterRepository.GetLanguagesAsync(null, languageName, ct);
            if (existingLanguages.Any(l => l.LanguageName.Equals(languageName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Language '{languageName}' already exists.");

            await _masterRepository.AddLanguageAsync(languageName, userId, ct);
        }

        public async Task<bool> UpdateLanguageAsync(short id, string languageName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(languageName))
                throw new ArgumentException("LanguageName cannot be null or empty", nameof(languageName));

            var existingLanguages = await _masterRepository.GetLanguagesAsync(null, languageName, ct);
            if (existingLanguages.Any(l => l.LanguageId != id && l.LanguageName.Equals(languageName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Language '{languageName}' already exists.");

            var updated = await _masterRepository.UpdateLanguageAsync(id, languageName, userId, ct);
            if (!updated)
                throw new InvalidOperationException($"Language with Id {id} not found for update.");

            return updated;
        }

        public async Task<bool> DeleteLanguageAsync(short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var deleted = await _masterRepository.DeleteLanguageAsync(id, userId, ct);
            if (!deleted)
                throw new InvalidOperationException($"Language with Id {id} not found for deletion.");

            return deleted;
        }

        public async Task<IEnumerable<Team>> GetTeamsAsync(short? id, string? name, CancellationToken ct = default)
        {
            return await _masterRepository.GetTeamsAsync(id, name, ct);
        }

        public async Task AddTeamAsync(string teamName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(teamName))
                throw new ArgumentException("TeamName cannot be null or empty", nameof(teamName));

            var existingTeams = await _masterRepository.GetTeamsAsync(null, teamName, ct);
            if (existingTeams.Any(t => t.TeamName.Equals(teamName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Team '{teamName}' already exists.");

            await _masterRepository.AddTeamAsync(teamName, userId, ct);
        }

        public async Task<bool> UpdateTeamAsync(short id, string teamName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(teamName))
                throw new ArgumentException("TeamName cannot be null or empty", nameof(teamName));

            var existingTeams = await _masterRepository.GetTeamsAsync(null, teamName, ct);
            if (existingTeams.Any(t => t.TeamId != id && t.TeamName.Equals(teamName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Team '{teamName}' already exists.");

            var updated = await _masterRepository.UpdateTeamAsync(id, teamName, userId, ct);
            if (!updated)
                throw new InvalidOperationException($"Team with Id {id} not found for update.");

            return updated;
        }

        public async Task<bool> DeleteTeamAsync(short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var deleted = await _masterRepository.DeleteTeamAsync(id, userId, ct);
            if (!deleted)
                throw new InvalidOperationException($"Team with Id {id} not found for deletion.");

            return deleted;
        }



        public async Task<IEnumerable<ShiftDto>> GetShiftsAsync(
             int? shiftId = null,
             bool? isActive = null,
             CancellationToken ct = default)
        {
            return await _masterRepository.GetShiftsAsync(shiftId, isActive, ct);
        }

        public async Task<bool> CreateShiftAsync(ShiftInDto dto, int userIdFromToken, CancellationToken ct = default)
        {
            return await _masterRepository.CreateShiftAsync(dto, userIdFromToken, ct);
        }

        public async Task<bool> UpdateShiftAsync(ShiftUpdateDto dto, int userIdFromToken, CancellationToken ct = default)
        {
            return await _masterRepository.UpdateShiftAsync(dto, userIdFromToken, ct);
        }

        public async Task<bool> DeleteShiftAsync(int shiftId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            return await _masterRepository.DeleteShiftAsync(shiftId, deletedBy, reasonText, ct);
        }

        public async Task<IEnumerable<AchievementType>> GetAchievementTypesAsync(int? id, string? typeName, CancellationToken ct = default)
        {
            return await _masterRepository.GetAchievementTypesAsync(id, typeName, ct);
        }

        public async Task AddAchievementTypeAsync(string typeName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                throw new ArgumentException("TypeName cannot be null or empty", nameof(typeName));

            var existingTypes = await _masterRepository.GetAchievementTypesAsync(null, typeName, ct);
            if (existingTypes.Any(a => a.TypeName.Equals(typeName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Achievement type '{typeName}' already exists.");

            await _masterRepository.AddAchievementTypeAsync(typeName, userId, ct);
        }

        public async Task<bool> UpdateAchievementTypeAsync(int id, string typeName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                throw new ArgumentException("TypeName cannot be null or empty", nameof(typeName));

            var existingTypes = await _masterRepository.GetAchievementTypesAsync(null, typeName, ct);
            if (existingTypes.Any(a => a.AchievementTypeId != id && a.TypeName.Equals(typeName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Achievement type '{typeName}' already exists.");

            var updated = await _masterRepository.UpdateAchievementTypeAsync(id, typeName, userId, ct);
            if (!updated)
                throw new InvalidOperationException($"Achievement type with Id {id} not found for update.");

            return updated;
        }

        public async Task<bool> DeleteAchievementTypeAsync(int id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var deleted = await _masterRepository.DeleteAchievementTypeAsync(id, userId, ct);
            if (!deleted)
                throw new InvalidOperationException($"Achievement type with Id {id} not found for deletion.");

            return deleted;
        }
        public async Task<IEnumerable<GetMenuDto>> GetMenusAsync(int? id, CancellationToken ct = default)
        {
            return await _masterRepository.GetMenusAsync(id, ct);
        }

        public async Task AddMenuAsync(MenuDto menuDto, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(menuDto.MenuName))
                throw new ArgumentException("MenuName cannot be null or empty.", nameof(menuDto.MenuName));

            // Check if a menu with the same name exists under the same parent
            var existingMenus = await _masterRepository.GetMenusAsync(null, ct);
            if (existingMenus.Any(m =>
                m.MenuName.Equals(menuDto.MenuName, StringComparison.OrdinalIgnoreCase) &&
                m.MenuParentId == menuDto.ParentId))
            {
                throw new InvalidOperationException(
                    $"Menu '{menuDto.MenuName}' already exists under the same parent."
                );
            }

            await _masterRepository.AddMenuAsync(menuDto, userId, ct);
        }

        public async Task<bool> UpdateMenuAsync(int id, MenuDto menuDto, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(menuDto.MenuName))
                throw new ArgumentException("MenuName cannot be null or empty.", nameof(menuDto.MenuName));

            // Prevent duplicate (other than self)
            var existingMenus = await _masterRepository.GetMenusAsync(null, ct);
            if (existingMenus.Any(m =>
                m.MenuId != id &&
                m.MenuName.Equals(menuDto.MenuName, StringComparison.OrdinalIgnoreCase) &&
                m.MenuParentId == menuDto.ParentId))
            {
                throw new InvalidOperationException(
                    $"Menu '{menuDto.MenuName}' already exists under the same parent."
                );
            }

            var updated = await _masterRepository.UpdateMenuAsync(id, menuDto, userId, ct);
            if (!updated)
                throw new InvalidOperationException($"Menu with Id {id} not found for update.");

            return updated;
        }

        public async Task<bool> DeleteMenuAsync(int id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var deleted = await _masterRepository.DeleteMenuAsync(id, userId, ct);
            if (!deleted)
                throw new InvalidOperationException($"Menu with Id {id} not found for deletion.");

            return deleted;
        }
        public async Task<IEnumerable<MenuTransactionDtos>> GetMenuTransactionsAsync(long? id = null, short? roleId = null, CancellationToken ct = default)
        {
            return await _masterRepository.GetMenuTransactionsAsync(id, roleId, ct);
        }

        public async Task AddMenuTransactionAsync(MenuTransactionDto dto, int userId, CancellationToken ct = default)
        {
            if (dto == null)
                throw new ArgumentException("MenuTransaction data cannot be null", nameof(dto));

            if (dto.RoleId == null || dto.RoleId <= 0)
                throw new ArgumentException("RoleId must be provided.", nameof(dto.RoleId));

            if (dto.Menus == null || !dto.Menus.Any())
                throw new ArgumentException("At least one menu entry must be provided.", nameof(dto.Menus));

            var existingEntities = await _context.MenuTransactions
                .Where(mt => mt.RoleId == dto.RoleId && mt.IsActive == true)
                .ToListAsync(ct);

            if (existingEntities.Any(mt => mt.MenuId == JsonSerializer.Serialize(dto.Menus)))
                throw new InvalidOperationException("An identical MenuTransaction already exists for this role.");

            await _masterRepository.AddMenuTransactionAsync(dto, userId, ct);
        }

        public async Task<bool> UpdateMenuTransactionAsync(long id, MenuTransactionDto dto, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            if (dto == null)
                throw new ArgumentException("MenuTransaction data cannot be null", nameof(dto));

            if (dto.RoleId == null || dto.RoleId <= 0)
                throw new ArgumentException("RoleId must be provided.", nameof(dto.RoleId));

            if (dto.Menus == null || !dto.Menus.Any())
                throw new ArgumentException("At least one menu entry must be provided.", nameof(dto.Menus));

            var existing = await _masterRepository.GetMenuTransactionsAsync(null, dto.RoleId, ct);
            var newJson = JsonSerializer.Serialize(dto.Menus);

            var updated = await _masterRepository.UpdateMenuTransactionAsync(id, dto, userId, ct);
            if (!updated)
                throw new InvalidOperationException($"MenuTransaction with Id {id} not found for update.");

            return updated;
        }

        public async Task<bool> DeleteMenuTransactionAsync(long id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var deleted = await _masterRepository.DeleteMenuTransactionAsync(id, userId, ct);
            if (!deleted)
                throw new InvalidOperationException($"MenuTransaction with Id {id} not found for deletion.");

            return deleted;
        }

        public async Task<IEnumerable<MasterMetaDto>> GetMasterMetaAsync(short? id, string? name, CancellationToken ct = default)
        {
            return await _masterRepository.GetMasterMetaAsync(id, name, ct);
        }

        public async Task AddMasterMetaAsync(MasterMetaInDto dto, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(dto.MasterName))
                throw new ArgumentException("MasterName cannot be null or empty", nameof(dto.MasterName));

            var existingMasters = await _masterRepository.GetMasterMetaAsync(null, dto.MasterName, ct);
            if (existingMasters.Any(m => m.MasterName.Equals(dto.MasterName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"MasterMeta '{dto.MasterName}' already exists.");

            await _masterRepository.AddMasterMetaAsync(dto, userId, ct);
        }

        public async Task<bool> UpdateMasterMetaAsync(short id, MasterMetaInDto dto, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(dto.MasterName))
                throw new ArgumentException("MasterName cannot be null or empty", nameof(dto.MasterName));

            var existingMasters = await _masterRepository.GetMasterMetaAsync(null, dto.MasterName, ct);
            if (existingMasters.Any(m => m.MasterId != id && m.MasterName.Equals(dto.MasterName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"MasterMeta '{dto.MasterName}' already exists.");

            var updated = await _masterRepository.UpdateMasterMetaAsync(id, dto, userId, ct);
            if (!updated)
                throw new InvalidOperationException($"MasterMeta with Id {id} not found for update.");

            return updated;
        }

        public async Task<bool> DeleteMasterMetaAsync(short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var deleted = await _masterRepository.DeleteMasterMetaAsync(id, userId, ct);
            if (!deleted)
                throw new InvalidOperationException($"MasterMeta with Id {id} not found for deletion.");

            return deleted;
        }

        public async Task<IEnumerable<ShiftType>> GetShiftTypesAsync(int? id, string? name, CancellationToken ct = default)
        {
            return await _masterRepository.GetShiftTypesAsync(id, name, ct);
        }

        // Add new ShiftType
        public async Task AddShiftTypeAsync(string shiftTypeName, int userId, CancellationToken ct = default)
        {
            shiftTypeName = shiftTypeName?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(shiftTypeName))
                throw new ArgumentException("ShiftTypeName cannot be null or empty", nameof(shiftTypeName));

            var existing = await _masterRepository.GetShiftTypesAsync(null, shiftTypeName, ct);
            if (existing.Any(s => s.ShiftTypeName.Equals(shiftTypeName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"ShiftType '{shiftTypeName}' already exists.");

            await _masterRepository.AddShiftTypeAsync(shiftTypeName, userId, ct);
        }

        // Update ShiftType
        public async Task<bool> UpdateShiftTypeAsync(int id, string shiftTypeName, int userId, CancellationToken ct = default)
        {
            shiftTypeName = shiftTypeName?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(shiftTypeName))
                throw new ArgumentException("ShiftTypeName cannot be null or empty", nameof(shiftTypeName));

            var existing = await _masterRepository.GetShiftTypesAsync(null, shiftTypeName, ct);
            if (existing.Any(s => s.ShiftTypeId != id && s.ShiftTypeName.Equals(shiftTypeName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"ShiftType '{shiftTypeName}' already exists.");

            var updated = await _masterRepository.UpdateShiftTypeAsync(id, shiftTypeName, userId, ct);
            if (!updated)
                throw new InvalidOperationException($"ShiftType with Id {id} not found for update.");

            return updated;
        }

        // Soft delete ShiftType
        public async Task<bool> DeleteShiftTypeAsync(int id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var deleted = await _masterRepository.DeleteShiftTypeAsync(id, userId, ct);
            if (!deleted)
                throw new InvalidOperationException($"ShiftType with Id {id} not found for deletion.");

            return deleted;
        }

    }
}
