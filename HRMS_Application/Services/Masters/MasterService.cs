using HRMS_Application.Interfaces.Masters;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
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
        private readonly IAuditRepository _auditRepository;
        public MasterService(IMasterRepo roleRepository, HRMSDbContext context, IAuditRepository auditRepository )
        {
            _masterRepository = roleRepository;
            _context = context;
            _auditRepository = auditRepository;
        }

        public async Task<IEnumerable<Role>> GetRolesAsync(short? id, string? name, Guid companyId, CancellationToken ct = default)
        {
            var roles = await _masterRepository.GetRolesAsync(id, name, companyId, ct);
            return roles;
        }

        public async Task AddRoleAsync(string roleName, int userId, Guid companyId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                throw new ArgumentException("RoleName cannot be null or empty", nameof(roleName));

            var existingRoles = await _masterRepository.GetRolesAsync(null, roleName, companyId, ct);
            if (existingRoles.Any(r => r.RoleName.Equals(roleName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Role '{roleName}' already exists for this company.");

            var role = new Role
            {
                RoleName = roleName,
                CompanyId = companyId,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            role = await _masterRepository.AddRoleAsync(role, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Role),
                role.RoleId.ToString(),
                null,
                JsonSerializer.Serialize(role),
               reasonText: "Role Created",
                userId,
                ct);

            role.ReasonId = auditId;
            await _masterRepository.UpdateRoleAsync(role, ct);
        }


        public async Task<bool> UpdateRoleAsync(short id, string roleName, int userId, Guid companyId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                throw new ArgumentException("RoleName cannot be null or empty", nameof(roleName));

            var existingRoles = await _masterRepository.GetRolesAsync(null, roleName, companyId, ct);
            if (existingRoles.Any(r => r.RoleId != id && r.RoleName.Equals(roleName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Role '{roleName}' already exists for this company.");

            var role = await _masterRepository.GetRoleByIdAsync(id, ct);
            if (role == null || role.CompanyId != companyId) // 🔑 make sure company matches
                throw new InvalidOperationException($"Role with Id {id} not found for update in this company.");

            var oldValueJson = JsonSerializer.Serialize(role);

            role.RoleName = roleName;
            role.EditedBy = userId;
            role.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateRoleAsync(role, ct);

            var newValueJson = JsonSerializer.Serialize(role);

            var auditId = await _auditRepository.AddAsync(
                nameof(Role),
                role.RoleId.ToString(),
                oldValueJson,
                newValueJson,
                "Role Updated",
                userId,
                ct);

            role.ReasonId = auditId;
            await _masterRepository.UpdateRoleAsync(role, ct);

            return true;
        }


        public async Task<bool> DeleteRoleAsync(short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var role = await _masterRepository.GetRoleByIdAsync(id, ct);
            if (role == null)
                throw new InvalidOperationException($"Role with Id {id} not found for deletion.");

            var oldValueJson = JsonSerializer.Serialize(role);

            role.IsActive = false;
            role.EditedBy = userId;
            role.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateRoleAsync(role, ct);

            var newValueJson = JsonSerializer.Serialize(role);

            var auditId = await _auditRepository.AddAsync(
                nameof(Role),
                role.RoleId.ToString(),
                oldValueJson,
                newValueJson,
                "Role marked as inactive (soft delete)",
                userId,
                ct);

            role.ReasonId = auditId;
            await _masterRepository.UpdateRoleAsync(role, ct);

            return true;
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

            var country = new Country
            {
                CountryName = countryName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            country = await _masterRepository.AddCountryAsync(country, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Country),
                country.CountryId.ToString(),
                null,
                JsonSerializer.Serialize(country),
                "Country Created",
                userId,
                ct);

            country.ReasonId = auditId;
            await _masterRepository.UpdateCountryAsync(country, ct);
        }

        public async Task<bool> UpdateCountryAsync(short id, string countryName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(countryName))
                throw new ArgumentException("CountryName cannot be null or empty", nameof(countryName));

            var existingCountries = await _masterRepository.GetCountriesAsync(null, countryName, ct);
            if (existingCountries.Any(c => c.CountryId != id && c.CountryName.Equals(countryName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Country '{countryName}' already exists.");

            var country = await _masterRepository.GetCountryByIdAsync(id, ct);
            if (country == null)
                throw new InvalidOperationException($"Country with Id {id} not found for update.");

            var oldValueJson = JsonSerializer.Serialize(country);

            country.CountryName = countryName;
            country.EditedBy = userId;
            country.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateCountryAsync(country, ct);

            var newValueJson = JsonSerializer.Serialize(country);

            var auditId = await _auditRepository.AddAsync(
                nameof(Country),
                country.CountryId.ToString(),
                oldValueJson,
                newValueJson,
                "Country Updated",
                userId,
                ct);

            country.ReasonId = auditId;
            await _masterRepository.UpdateCountryAsync(country, ct);

            return true;
        }

        public async Task<bool> DeleteCountryAsync(short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var country = await _masterRepository.GetCountryByIdAsync(id, ct);
            if (country == null)
                throw new InvalidOperationException($"Country with Id {id} not found for deletion.");

            var oldValueJson = JsonSerializer.Serialize(country);

            country.IsActive = false;
            country.EditedBy = userId;
            country.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateCountryAsync(country, ct);

            var newValueJson = JsonSerializer.Serialize(country);

            var auditId = await _auditRepository.AddAsync(
                nameof(Country),
                country.CountryId.ToString(),
                oldValueJson,
                newValueJson,
                "Country marked as inactive (soft delete)",
                userId,
                ct);

            country.ReasonId = auditId;
            await _masterRepository.UpdateCountryAsync(country, ct);

            return true;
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

            var state = new State
            {
                StateName = stateName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            state = await _masterRepository.AddStateAsync(state, ct);

            // Audit logging
            var auditId = await _auditRepository.AddAsync(
                nameof(State),
                state.StateId.ToString(),
                null,
                JsonSerializer.Serialize(state),
                "State Created",
                userId,
                ct);

            state.ReasonId = auditId;
            await _masterRepository.UpdateStateAsync(state, ct);

           
        }

        public async Task<bool> UpdateStateAsync(short id, string stateName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(stateName))
                throw new ArgumentException("StateName cannot be null or empty", nameof(stateName));

            var state = await _masterRepository.GetStateByIdAsync(id, ct);
            if (state == null)
                throw new InvalidOperationException($"State with Id {id} not found for update.");

            var existingStates = await _masterRepository.GetStatesAsync(null, stateName, ct);
            if (existingStates.Any(s => s.StateId != id && s.StateName.Equals(stateName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"State '{stateName}' already exists.");

            var oldValue = JsonSerializer.Serialize(state);

            state.StateName = stateName;
            state.EditedBy = userId;
            state.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateStateAsync(state, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(State),
                state.StateId.ToString(),
                oldValue,
                JsonSerializer.Serialize(state),
                "State Updated",
                userId,
                ct);

            state.ReasonId = auditId;
            await _masterRepository.UpdateStateAsync(state, ct);

            return true;
        }

        public async Task<bool> DeleteStateAsync(short id, int userId, CancellationToken ct = default)
        {
            var state = await _masterRepository.GetStateByIdAsync(id, ct);
            if (state == null)
                throw new InvalidOperationException($"State with Id {id} not found for deletion.");

            var oldValue = JsonSerializer.Serialize(state);

            state.IsActive = false;
            state.EditedBy = userId;
            state.EditedAt = DateTime.UtcNow;

            await _masterRepository.DeleteStateAsync(state, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(State),
                state.StateId.ToString(),
                oldValue,
                JsonSerializer.Serialize(state),
                "State marked as inactive (soft delete)",
                userId,
                ct);

            state.ReasonId = auditId;
            await _masterRepository.UpdateStateAsync(state, ct);

            return true;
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

            var city = new City
            {
                CityName = cityName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            city = await _masterRepository.AddCityAsync(city, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(City),
                city.CityId.ToString(),
                null,
                JsonSerializer.Serialize(city),
                "City Created",
                userId,
                ct);

            city.ReasonId = auditId;
            await _masterRepository.UpdateCityAsync(city, ct);
        }

        public async Task<bool> UpdateCityAsync(short id, string cityName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(cityName))
                throw new ArgumentException("CityName cannot be null or empty", nameof(cityName));

            var existingCities = await _masterRepository.GetCitiesAsync(null, cityName, ct);
            if (existingCities.Any(c => c.CityId != id && c.CityName.Equals(cityName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"City '{cityName}' already exists.");

            var city = await _masterRepository.GetCityByIdAsync(id, ct);
            if (city == null) return false;

            var oldValueJson = JsonSerializer.Serialize(city);

            city.CityName = cityName;
            city.EditedBy = userId;
            city.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateCityAsync(city, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(City),
                city.CityId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(city),
                "City Updated",
                userId,
                ct);

            city.ReasonId = auditId;
            await _masterRepository.UpdateCityAsync(city, ct);

            return true;
        }

        public async Task<bool> DeleteCityAsync(short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0", nameof(id));

            var city = await _masterRepository.GetCityByIdAsync(id, ct);
            if (city == null) return false;

            var oldValueJson = JsonSerializer.Serialize(city);

            city.IsActive = false;
            city.EditedBy = userId;
            city.EditedAt = DateTime.UtcNow;

            await _masterRepository.DeleteCityAsync(city, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(City),
                city.CityId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(city),
                "City marked as inactive (soft delete)",
                userId,
                ct);

            city.ReasonId = auditId;
            await _masterRepository.UpdateCityAsync(city, ct);

            return true;
        }
        public async Task<IEnumerable<Department>> GetDepartmentsAsync(Guid companyId, short? id, string? name, CancellationToken ct = default)
        {
            var query = await _masterRepository.GetDepartmentsAsync(id, name, ct);
            return query.Where(d => d.CompanyId == companyId);
        }

        public async Task AddDepartmentAsync(Guid companyId, string departmentName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(departmentName))
                throw new ArgumentException("DepartmentName cannot be null or empty", nameof(departmentName));

            var existingDepartments = await _masterRepository.GetDepartmentsAsync(null, departmentName, ct);
            if (existingDepartments.Any(d =>
                d.CompanyId == companyId &&
                d.DepartmentName.Equals(departmentName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"Department '{departmentName}' already exists for this company.");
            }

            var department = new Department
            {
                DepartmentName = departmentName,
                CompanyId = companyId,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            department = await _masterRepository.AddDepartmentAsync(department, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Department),
                department.DepartmentId.ToString(),
                null,
                JsonSerializer.Serialize(department),
                "Department Created",
                userId,
                ct);

            department.ReasonId = auditId;
            await _masterRepository.UpdateDepartmentAsync(department, ct);
        }

        public async Task<bool> UpdateDepartmentAsync(Guid companyId, short id, string departmentName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(departmentName))
                throw new ArgumentException("DepartmentName cannot be null or empty", nameof(departmentName));

            var department = await _masterRepository.GetDepartmentByIdAsync(id, ct);
            if (department == null || department.CompanyId != companyId) return false;

            var existingDepartments = await _masterRepository.GetDepartmentsAsync(null, departmentName, ct);
            if (existingDepartments.Any(d =>
                d.CompanyId == companyId &&
                d.DepartmentId != id &&
                d.DepartmentName.Equals(departmentName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"Department '{departmentName}' already exists for this company.");
            }

            var oldValueJson = JsonSerializer.Serialize(department);

            department.DepartmentName = departmentName;
            department.EditedBy = userId;
            department.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateDepartmentAsync(department, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Department),
                department.DepartmentId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(department),
                "Department Updated",
                userId,
                ct);

            department.ReasonId = auditId;
            await _masterRepository.UpdateDepartmentAsync(department, ct);

            return true;
        }

        public async Task<bool> DeleteDepartmentAsync(Guid companyId, short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0", nameof(id));

            var department = await _masterRepository.GetDepartmentByIdAsync(id, ct);
            if (department == null || department.CompanyId != companyId) return false;

            var oldValueJson = JsonSerializer.Serialize(department);

            department.IsActive = false;
            department.EditedBy = userId;
            department.EditedAt = DateTime.UtcNow;

            await _masterRepository.DeleteDepartmentAsync(department, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Department),
                department.DepartmentId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(department),
                "Department marked as inactive (soft delete)",
                userId,
                ct);

            department.ReasonId = auditId;
            await _masterRepository.UpdateDepartmentAsync(department, ct);

            return true;
        }

        public async Task<IEnumerable<Designation>> GetDesignationsAsync(Guid companyId, short? id, string? name, CancellationToken ct = default)
        {
            var query = await _masterRepository.GetDesignationsAsync(id, name, ct);
            return query.Where(d => d.CompanyId == companyId && d.IsActive);
        }

        public async Task AddDesignationAsync(Guid companyId, string designationName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(designationName))
                throw new ArgumentException("DesignationName cannot be null or empty.", nameof(designationName));

            var existingDesignations = await _masterRepository.GetDesignationsAsync(null, designationName, ct);
            if (existingDesignations.Any(d =>
                d.CompanyId == companyId &&
                d.DesignationName.Equals(designationName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"Designation '{designationName}' already exists for this company.");
            }

            var designation = new Designation
            {
                DesignationName = designationName,
                CompanyId = companyId,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            designation = await _masterRepository.AddDesignationAsync(designation, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Designation),
                designation.DesignationId.ToString(),
                oldValue: null,
                newValue: JsonSerializer.Serialize(designation),
                reasonText: "Designation Created",
                userId,
                ct
            );

            designation.ReasonId = auditId;
            await _masterRepository.UpdateDesignationAsync(designation, ct);
        }

        public async Task<bool> UpdateDesignationAsync(Guid companyId, short id, string designationName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(designationName))
                throw new ArgumentException("DesignationName cannot be null or empty.", nameof(designationName));

            var designation = await _masterRepository.GetDesignationByIdAsync(id, ct);
            if (designation == null || designation.CompanyId != companyId)
                return false;

            var existingDesignations = await _masterRepository.GetDesignationsAsync(null, designationName, ct);
            if (existingDesignations.Any(d =>
                d.CompanyId == companyId &&
                d.DesignationId != id &&
                d.DesignationName.Equals(designationName, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"Designation '{designationName}' already exists for this company.");
            }

            var oldValueJson = JsonSerializer.Serialize(designation);

            designation.DesignationName = designationName;
            designation.EditedBy = userId;
            designation.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateDesignationAsync(designation, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Designation),
                designation.DesignationId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(designation),
                "Designation Updated",
                userId,
                ct
            );

            designation.ReasonId = auditId;
            await _masterRepository.UpdateDesignationAsync(designation, ct);

            return true;
        }

        public async Task<bool> DeleteDesignationAsync(Guid companyId, short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var designation = await _masterRepository.GetDesignationByIdAsync(id, ct);
            if (designation == null || designation.CompanyId != companyId)
                return false;

            var oldValueJson = JsonSerializer.Serialize(designation);

            designation.IsActive = false;
            designation.EditedBy = userId;
            designation.EditedAt = DateTime.UtcNow;

            await _masterRepository.DeleteDesignationAsync(designation, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Designation),
                designation.DesignationId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(designation),
                "Designation marked as inactive (soft delete)",
                userId,
                ct
            );

            designation.ReasonId = auditId;
            await _masterRepository.UpdateDesignationAsync(designation, ct);

            return true;
        }


        public async Task<IEnumerable<Language>> GetLanguagesAsync(short? id, string? name, CancellationToken ct = default)
        {
            return await _masterRepository.GetLanguagesAsync(id, name, ct);
        }

        public async Task AddLanguageAsync(string languageName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(languageName))
                throw new ArgumentException("LanguageName cannot be null or empty.", nameof(languageName));

            var existingLanguages = await _masterRepository.GetLanguagesAsync(null, languageName, ct);
            if (existingLanguages.Any(l => l.LanguageName.Equals(languageName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Language '{languageName}' already exists.");

            var language = new Language
            {
                LanguageName = languageName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            language = await _masterRepository.AddLanguageAsync(language, ct);

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(Language),
                language.LanguageId.ToString(),
                oldValue: null,
                newValue: JsonSerializer.Serialize(language),
                reasonText: "Language Created",
                userId,
                ct
            );

            language.ReasonId = auditId;
            await _masterRepository.UpdateLanguageAsync(language, ct);
        }

        public async Task<bool> UpdateLanguageAsync(short id, string languageName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(languageName))
                throw new ArgumentException("LanguageName cannot be null or empty.", nameof(languageName));

            var existingLanguages = await _masterRepository.GetLanguagesAsync(null, languageName, ct);
            if (existingLanguages.Any(l => l.LanguageId != id && l.LanguageName.Equals(languageName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Language '{languageName}' already exists.");

            var language = await _masterRepository.GetLanguageByIdAsync(id, ct);
            if (language == null) return false;

            var oldValueJson = JsonSerializer.Serialize(language);

            language.LanguageName = languageName;
            language.EditedBy = userId;
            language.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateLanguageAsync(language, ct);

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(Language),
                language.LanguageId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(language),
                "Language Updated",
                userId,
                ct
            );

            language.ReasonId = auditId;
            await _masterRepository.UpdateLanguageAsync(language, ct);

            return true;
        }

        public async Task<bool> DeleteLanguageAsync(short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var language = await _masterRepository.GetLanguageByIdAsync(id, ct);
            if (language == null) return false;

            var oldValueJson = JsonSerializer.Serialize(language);

            language.IsActive = false;
            language.EditedBy = userId;
            language.EditedAt = DateTime.UtcNow;

            await _masterRepository.DeleteLanguageAsync(language, ct);

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(Language),
                language.LanguageId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(language),
                "Language marked as inactive (soft delete)",
                userId,
                ct
            );

            language.ReasonId = auditId;
            await _masterRepository.UpdateLanguageAsync(language, ct);

            return true;
        }

        public async Task<IEnumerable<Team>> GetTeamsAsync(Guid companyId, short? id, string? name, CancellationToken ct = default)
        {
            return await _masterRepository.GetTeamsAsync( id, name, ct);
        }

        public async Task AddTeamAsync(Guid companyId, string teamName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(teamName))
                throw new ArgumentException("TeamName cannot be null or empty.", nameof(teamName));

            var existingTeams = await _masterRepository.GetTeamsAsync( null, teamName, ct);
            if (existingTeams.Any(t => t.TeamName.Equals(teamName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Team '{teamName}' already exists.");

            var team = new Team
            {
                CompanyId = companyId,
                TeamName = teamName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            team = await _masterRepository.AddTeamAsync(team, ct);

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(Team),
                team.TeamId.ToString(),
                oldValue: null,
                newValue: JsonSerializer.Serialize(team),
                reasonText: "Team Created",
                userId,
                ct
            );

            team.ReasonId = auditId;
            await _masterRepository.UpdateTeamAsync(team, ct);
        }

        public async Task<bool> UpdateTeamAsync(Guid companyId, short id, string teamName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(teamName))
                throw new ArgumentException("TeamName cannot be null or empty.", nameof(teamName));

            var existingTeams = await _masterRepository.GetTeamsAsync(null, teamName, ct);
            if (existingTeams.Any(t => t.TeamId != id &&
                                       t.TeamName.Equals(teamName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Team '{teamName}' already exists.");

            var team = await _masterRepository.GetTeamByIdAsync(id, ct);
            if (team == null) return false;

            var oldValueJson = JsonSerializer.Serialize(team);

            team.TeamName = teamName;
            team.EditedBy = userId;
            team.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateTeamAsync(team, ct);

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(Team),
                team.TeamId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(team),
                "Team Updated",
                userId,
                ct
            );

            team.ReasonId = auditId;
            await _masterRepository.UpdateTeamAsync(team, ct);

            return true;
        }

        public async Task<bool> DeleteTeamAsync(Guid companyId, short id, int userId, CancellationToken ct = default)
        {
            if (id <= 0)
                throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var team = await _masterRepository.GetTeamByIdAsync( id,ct);
            if (team == null) return false;

            var oldValueJson = JsonSerializer.Serialize(team);

            team.IsActive = false;
            team.EditedBy = userId;
            team.EditedAt = DateTime.UtcNow;

            await _masterRepository.DeleteTeamAsync(team, ct);

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(Team),
                team.TeamId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(team),
                "Team marked as inactive (soft delete)",
                userId,
                ct
            );

            team.ReasonId = auditId;
            await _masterRepository.UpdateTeamAsync(team, ct);

            return true;
        }




        public async Task<IEnumerable<ShiftDto>> GetShiftsAsync(int? shiftId = null, bool? isActive = null, CancellationToken ct = default)
        {
            var query = from s in _context.Shifts
                        join createdByUser in _context.Users on s.CreatedBy equals createdByUser.UserId into createdByGroup
                        from createdByUser in createdByGroup.DefaultIfEmpty()
                        join editedByUser in _context.Users on s.EditedBy equals editedByUser.UserId into editedByGroup
                        from editedByUser in editedByGroup.DefaultIfEmpty()
                        where (!shiftId.HasValue || s.ShiftId == shiftId)
                              && (!isActive.HasValue || s.IsActive == isActive)
                        select new ShiftDto
                        {
                            ShiftId = s.ShiftId,
                            ShiftCode = s.ShiftCode,
                            ShiftName = s.ShiftName,
                            StartTime = s.StartTime,
                            ShiftTypeId = s.ShiftTypeId,
                            EndTime = s.EndTime,
                            CrossMidnight = s.CrossMidnight,
                            BreakMinutes = s.BreakMinutes,
                            GraceInMinutes = s.GraceInMinutes,
                            GraceOutMinutes = s.GraceOutMinutes,
                            MinHours = s.MinHours,
                            MaxHours = s.MaxHours,
                            IsActive = s.IsActive,
                            CreatedBy = s.CreatedBy,
                            CreatedByName = createdByUser.UserName,
                            EditedBy = s.EditedBy,
                            EditedByName = editedByUser.UserName,
                            CreatedAt = s.CreatedAt,
                            EditedAt = s.EditedAt,
                            ReasonId = s.ReasonId
                        };

            return await query.ToListAsync(ct);
        }

        public async Task<bool> CreateShiftAsync(ShiftInDto dto, int userId, CancellationToken ct = default)
        {
            var entity = new Shift
            {
                ShiftCode = dto.ShiftCode,
                ShiftTypeId = dto.ShiftTypeId,
                ShiftName = dto.ShiftName,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                CrossMidnight = dto.CrossMidnight,
                BreakMinutes = dto.BreakMinutes,
                GraceInMinutes = dto.GraceInMinutes,
                GraceOutMinutes = dto.GraceOutMinutes,
                MinHours = dto.MinHours,
                MaxHours = dto.MaxHours,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            using var transaction = await _context.Database.BeginTransactionAsync(ct);

            // Save shift
            await _masterRepository.AddShiftAsync(entity, ct);

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(Shift),
                entity.ShiftId.ToString(),
                oldValue: null,
                newValue: JsonSerializer.Serialize(entity),
                reasonText: "Created new shift record",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateShiftAsync(entity, ct);

            await transaction.CommitAsync(ct);
            return true;
        }

        public async Task<bool> UpdateShiftAsync(ShiftUpdateDto dto, int userId, CancellationToken ct = default)
        {
            var entity = await _masterRepository.GetShiftByIdAsync(dto.ShiftId, ct);
            if (entity == null) throw new KeyNotFoundException($"Shift record {dto.ShiftId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.ShiftCode = dto.ShiftCode;
            entity.ShiftTypeId = dto.ShiftTypeId;
            entity.ShiftName = dto.ShiftName;
            entity.StartTime = dto.StartTime;
            entity.EndTime = dto.EndTime;
            entity.CrossMidnight = dto.CrossMidnight;
            entity.BreakMinutes = dto.BreakMinutes;
            entity.GraceInMinutes = dto.GraceInMinutes;
            entity.GraceOutMinutes = dto.GraceOutMinutes;
            entity.MinHours = dto.MinHours;
            entity.MaxHours = dto.MaxHours;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _context.Database.BeginTransactionAsync(ct);

            await _masterRepository.UpdateShiftAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Shift),
                entity.ShiftId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(entity),
                dto.ReasonToEdit ?? "Updated shift record",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateShiftAsync(entity, ct);

            await transaction.CommitAsync(ct);
            return true;
        }

        public async Task<bool> DeleteShiftAsync(int shiftId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _masterRepository.GetShiftByIdAsync(shiftId, ct);
            if (entity == null) throw new KeyNotFoundException($"Shift record {shiftId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _context.Database.BeginTransactionAsync(ct);

            await _masterRepository.DeleteShiftAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Shift),
                entity.ShiftId.ToString(),
                oldSnapshot,
                JsonSerializer.Serialize(entity),
                reasonText ?? "Soft deleted shift record",
                deletedBy,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateShiftAsync(entity, ct);

            await transaction.CommitAsync(ct);
            return true;
        }

        public async Task<IEnumerable<AchievementType>> GetAchievementTypesAsync(int? id = null, string? typeName = null, CancellationToken ct = default)
        {
            return await _masterRepository.GetAchievementTypesAsync(id, typeName, ct);
        }

        public async Task AddAchievementTypeAsync(string typeName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                throw new ArgumentException("TypeName cannot be null or empty.", nameof(typeName));

            // Check duplicates
            var existingTypes = await _masterRepository.GetAchievementTypesAsync(null, typeName, ct);
            if (existingTypes.Any(a => a.TypeName.Equals(typeName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Achievement type '{typeName}' already exists.");

            var entity = new AchievementType
            {
                TypeName = typeName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            using var transaction = await _context.Database.BeginTransactionAsync(ct);

            await _masterRepository.AddAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(AchievementType),
                entity.AchievementTypeId.ToString(),
                oldValue: null,
                newValue: JsonSerializer.Serialize(entity),
                reasonText: "Achievement Type Created",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            await transaction.CommitAsync(ct);
        }

        public async Task<bool> UpdateAchievementTypeAsync(int id, string typeName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                throw new ArgumentException("TypeName cannot be null or empty.", nameof(typeName));

            var entity = await _masterRepository.GetByIdAsync(id, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Achievement Type with Id {id} not found.");

            // Check duplicates
            var existingTypes = await _masterRepository.GetAchievementTypesAsync(null, typeName, ct);
            if (existingTypes.Any(a => a.AchievementTypeId != id && a.TypeName.Equals(typeName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Achievement type '{typeName}' already exists.");

            var oldValueJson = JsonSerializer.Serialize(entity);

            entity.TypeName = typeName;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _context.Database.BeginTransactionAsync(ct);

            await _masterRepository.UpdateAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(AchievementType),
                entity.AchievementTypeId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(entity),
                "Achievement Type Updated",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            await transaction.CommitAsync(ct);
            return true;
        }

        public async Task<bool> DeleteAchievementTypeAsync(int id, int userId, CancellationToken ct = default)
        {
            var entity = await _masterRepository.GetByIdAsync(id, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Achievement Type with Id {id} not found.");

            var oldValueJson = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _context.Database.BeginTransactionAsync(ct);

            await _masterRepository.DeleteAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(AchievementType),
                entity.AchievementTypeId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(entity),
                "Achievement Type marked as inactive (soft delete)",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            await transaction.CommitAsync(ct);
            return true;
        }
        public async Task<IEnumerable<GetMenuDto>> GetMenusAsync(int? id = null, CancellationToken ct = default)
        {
            var menus = await _masterRepository.GetMenusAsync(id, ct);

            if (id.HasValue)
            {
                var target = menus.FirstOrDefault(m => m.MenuId == id.Value);
                if (target == null) return Enumerable.Empty<GetMenuDto>();
                return new List<GetMenuDto> { BuildMenuDto(target) };
            }

            return menus
                .Where(m => m.MenuParentId == null)
                .Select(BuildMenuDto)
                .ToList();
        }

        private GetMenuDto BuildMenuDto(Menu menu)
        {
            var children = menu.InverseMenuParent?
                .Where(c => c.IsActive)
                .Select(BuildMenuDto)
                .ToList();

            return new GetMenuDto
            {
                MenuId = menu.MenuId,
                MenuName = menu.MenuName,
                Path = menu.Path,
                MenuParentId = menu.MenuParentId,
                Children = children?.Any() == true ? children : null
            };
        }

        public async Task AddMenuAsync(MenuDto menuDto, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(menuDto.MenuName))
                throw new ArgumentException("MenuName cannot be null or empty.", nameof(menuDto.MenuName));

            // Duplicate check: only check within the same parent
            var existingMenus = await _masterRepository.GetMenusAsync(null, ct);
            if (existingMenus.Any(m =>
                m.MenuName.Equals(menuDto.MenuName, StringComparison.OrdinalIgnoreCase) &&
                m.MenuParentId == menuDto.ParentId))
            {
                throw new InvalidOperationException(
                    $"A menu with name '{menuDto.MenuName}' already exists under the same parent."
                );
            }

            var entity = new Menu
            {
                MenuName = menuDto.MenuName,
                Path = menuDto.Path,
                MenuParentId = menuDto.ParentId, // Parent can have multiple children
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            using var transaction = await _context.Database.BeginTransactionAsync(ct);
            await _masterRepository.AddAsync(entity, ct);

           
            var auditDto = new
            {
                entity.MenuId,
                entity.MenuName,
                entity.Path,
                entity.MenuParentId,
                entity.IsActive,
                entity.CreatedBy,
                entity.CreatedAt
            };

            var auditId = await _auditRepository.AddAsync(
                nameof(Menu),
                entity.MenuId.ToString(),
                oldValue: null,
                newValue: JsonSerializer.Serialize(auditDto),
                reasonText: "Menu Created",
                userId,
                ct
            );

            // Link ReasonId to menu and save
            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            await transaction.CommitAsync(ct);
        }


        public async Task<bool> UpdateMenuAsync(int id, MenuDto menuDto, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(menuDto.MenuName))
                throw new ArgumentException("MenuName cannot be null or empty.", nameof(menuDto.MenuName));

            var entity = await _masterRepository.GetByMenuIdAsync(id, ct);
            if (entity == null)
                throw new KeyNotFoundException($"Menu with Id {id} not found.");
            var existingMenus = await _masterRepository.GetMenusAsync(null, ct);
            if (existingMenus.Any(m =>
                m.MenuId != id &&
                m.MenuName.Equals(menuDto.MenuName, StringComparison.OrdinalIgnoreCase) &&
                m.MenuParentId == menuDto.ParentId))
            {
                throw new InvalidOperationException($"Menu '{menuDto.MenuName}' already exists under the same parent.");
            }

            var oldValueJson = JsonSerializer.Serialize(entity);

            entity.MenuName = menuDto.MenuName;
            entity.Path = menuDto.Path;
            entity.MenuParentId = menuDto.ParentId;
            entity.EditedBy = userId;
            entity.UpdatedAt = DateTime.UtcNow;

            using var transaction = await _context.Database.BeginTransactionAsync(ct);
            await _masterRepository.UpdateAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Menu),
                entity.MenuId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(entity),
                "Menu Updated",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            await transaction.CommitAsync(ct);
            return true;
        }

        public async Task<bool> DeleteMenuAsync(int id, int userId, CancellationToken ct = default)
        {
            var menu = await _masterRepository.GetByMenuIdAsync(id, ct);
            if (menu == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(menu);

            menu.IsActive = false;
            menu.EditedBy = userId;
            menu.UpdatedAt = DateTime.UtcNow;

            await _masterRepository.UpdateAsync(menu, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(Menu),
                menu.MenuId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(menu),
                "Menu marked as inactive (soft delete)",
                userId,
                ct
            );

            menu.ReasonId = auditId;
            await _masterRepository.UpdateAsync(menu, ct);

            return true;
        }

        public async Task<IEnumerable<MenuTransactionDtos>> GetMenuTransactionsAsync(long? id = null, short? roleId = null, CancellationToken ct = default)
        {
            var entities = await _masterRepository.GetAsync(id, roleId, ct);

            return entities.Select(mt => new MenuTransactionDtos
            {
                MenuTransactionId = mt.MenuTransactionId,
                RoleId = mt.RoleId,
                IsActive = mt.IsActive,
                Menus = JsonSerializer.Deserialize<List<MenuPermissionDto>>(mt.MenuId ?? "[]") ?? new List<MenuPermissionDto>()
            });
        }

        public async Task AddMenuTransactionAsync(MenuTransactionDto dto, int userId, CancellationToken ct = default)
        {
            if (dto == null)
                throw new ArgumentException("MenuTransaction data cannot be null", nameof(dto));
            if (dto.RoleId == null || dto.RoleId <= 0)
                throw new ArgumentException("RoleId must be provided.", nameof(dto.RoleId));
            if (dto.Menus == null || !dto.Menus.Any())
                throw new ArgumentException("At least one menu entry must be provided.", nameof(dto.Menus));

            // Duplicate check
            var existing = await _masterRepository.GetAsync(null, dto.RoleId, ct);
            var newJson = JsonSerializer.Serialize(dto.Menus);
            if (existing.Any(mt => mt.MenuId == newJson && mt.IsActive))
                throw new InvalidOperationException("An identical MenuTransaction already exists for this role.");

            var entity = new MenuTransaction
            {
                RoleId = dto.RoleId,
                MenuId = newJson,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            // Save entity
            await _masterRepository.AddAsync(entity, ct);

            // Audit log
            var auditId = await _auditRepository.AddAsync(
                nameof(MenuTransaction),
                entity.MenuTransactionId.ToString(),
                oldValue: null,
                newValue: newJson,
                reasonText: "Menu Transaction Created",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);
        }

        public async Task<bool> UpdateMenuTransactionAsync(long id, MenuTransactionDto dto, int userId, CancellationToken ct = default)
        {
            if (id <= 0) throw new ArgumentException("Id must be greater than 0.", nameof(id));
            if (dto == null) throw new ArgumentException("MenuTransaction data cannot be null", nameof(dto));
            if (dto.RoleId == null || dto.RoleId <= 0) throw new ArgumentException("RoleId must be provided.", nameof(dto.RoleId));
            if (dto.Menus == null || !dto.Menus.Any()) throw new ArgumentException("At least one menu entry must be provided.", nameof(dto.Menus));

            var entities = await _masterRepository.GetAsync(null, dto.RoleId, ct);
            var entity = entities.FirstOrDefault(mt => mt.MenuTransactionId == id && mt.IsActive);

            if (entity == null) throw new InvalidOperationException($"MenuTransaction with Id {id} not found.");

            var oldValue = entity.MenuId;
            var newValue = JsonSerializer.Serialize(dto.Menus);

            entity.MenuId = newValue;
            entity.RoleId = dto.RoleId;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateAsync(entity, ct);

            // Audit
            var auditId = await _auditRepository.AddAsync(
                nameof(MenuTransaction),
                entity.MenuTransactionId.ToString(),
                oldValue,
                newValue,
                reasonText: "Menu Transaction Updated",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            return true;
        }

        public async Task<bool> DeleteMenuTransactionAsync(long id, int userId, CancellationToken ct = default)
        {
            if (id <= 0) throw new ArgumentException("Id must be greater than 0.", nameof(id));

            var entities = await _masterRepository.GetAsync(id, null, ct);
            var entity = entities.FirstOrDefault(mt => mt.IsActive);

            if (entity == null) throw new InvalidOperationException($"MenuTransaction with Id {id} not found.");

            var oldValue = entity.MenuId;
            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(MenuTransaction),
                entity.MenuTransactionId.ToString(),
                oldValue,
                JsonSerializer.Serialize(entity),
                reasonText: "Menu Transaction marked inactive (soft delete)",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            return true;
        }
        public async Task<IEnumerable<MasterMetaDto>> GetMasterMetaAsync(short? id = null, string? name = null, CancellationToken ct = default)
        {
            var entities = await _masterRepository.GetMasterMetaAsync(id, name, ct);
            return entities.Select(m => new MasterMetaDto
            {
                MasterId = m.MasterId,
                MasterName = m.MasterName,
                ColumnName = m.ColumnName,
                EndpointName = m.EndpointName,
                IsActive = m.IsActive
            });
        }

        public async Task AddMasterMetaAsync(MasterMetaInDto dto, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(dto.MasterName))
                throw new ArgumentException("MasterName cannot be null or empty.", nameof(dto.MasterName));

            // Duplicate check
            var existing = await _masterRepository.GetMasterMetaAsync(null, dto.MasterName, ct);
            if (existing.Any(m => m.MasterName.Equals(dto.MasterName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"MasterMeta '{dto.MasterName}' already exists.");

            var entity = new MasterMetum
            {
                MasterName = dto.MasterName,
                ColumnName = dto.ColumnName,
                EndpointName = dto.EndpointName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            using var transaction = await _context.Database.BeginTransactionAsync(ct);

            await _masterRepository.AddAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(MasterMetum),
                entity.MasterId.ToString(),
                oldValue: null,
                newValue: JsonSerializer.Serialize(entity),
                reasonText: "MasterMeta Created",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            await transaction.CommitAsync(ct);
        }

        public async Task<bool> UpdateMasterMetaAsync(short id, MasterMetaInDto dto, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(dto.MasterName))
                throw new ArgumentException("MasterName cannot be null or empty.", nameof(dto.MasterName));

            var entity = await _masterRepository.GetByMasterIdAsync(id, ct);
            if (entity == null)
                throw new KeyNotFoundException($"MasterMeta with Id {id} not found.");

            // Duplicate check
            var existing = await _masterRepository.GetMasterMetaAsync(null, dto.MasterName, ct);
            if (existing.Any(m => m.MasterId != id && m.MasterName.Equals(dto.MasterName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"MasterMeta '{dto.MasterName}' already exists.");

            var oldValueJson = JsonSerializer.Serialize(entity);

            entity.MasterName = dto.MasterName;
            entity.ColumnName = dto.ColumnName;
            entity.EndpointName = dto.EndpointName;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _context.Database.BeginTransactionAsync(ct);

            await _masterRepository.UpdateAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(MasterMetum),
                entity.MasterId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(entity),
                "MasterMeta Updated",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            await transaction.CommitAsync(ct);
            return true;
        }

        public async Task<bool> DeleteMasterMetaAsync(short id, int userId, CancellationToken ct = default)
        {
            var entity = await _masterRepository.GetByMasterIdAsync(id, ct);
            if (entity == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(MasterMetum),
                entity.MasterId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(entity),
                "MasterMeta marked as inactive (soft delete)",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            return true;
        }


        public async Task<IEnumerable<ShiftType>> GetShiftTypesAsync(int? id = null, string? name = null, CancellationToken ct = default)
        {
            return await _masterRepository.GetShiftTypesAsync(id, name, ct);
        }

        public async Task AddShiftTypeAsync(string shiftTypeName, int userId, CancellationToken ct = default)
        {
            shiftTypeName = shiftTypeName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(shiftTypeName))
                throw new ArgumentException("ShiftTypeName cannot be null or empty", nameof(shiftTypeName));

            var existing = await _masterRepository.GetShiftTypesAsync(null, shiftTypeName, ct);
            if (existing.Any(s => s.ShiftTypeName.Equals(shiftTypeName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"ShiftType '{shiftTypeName}' already exists.");

            var entity = new ShiftType
            {
                ShiftTypeName = shiftTypeName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            using var transaction = await _context.Database.BeginTransactionAsync(ct);
            await _masterRepository.AddAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(ShiftType),
                entity.ShiftTypeId.ToString(),
                oldValue: null,
                newValue: JsonSerializer.Serialize(entity),
                reasonText: "ShiftType Created",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            await transaction.CommitAsync(ct);
        }

        public async Task<bool> UpdateShiftTypeAsync(int id, string shiftTypeName, int userId, CancellationToken ct = default)
        {
            shiftTypeName = shiftTypeName?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(shiftTypeName))
                throw new ArgumentException("ShiftTypeName cannot be null or empty", nameof(shiftTypeName));

            var entity = await _masterRepository.GetByshiftIdAsync(id, ct);
            if (entity == null)
                throw new KeyNotFoundException($"ShiftType with Id {id} not found.");

            var existing = await _masterRepository.GetShiftTypesAsync(null, shiftTypeName, ct);
            if (existing.Any(s => s.ShiftTypeId != id && s.ShiftTypeName.Equals(shiftTypeName, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"ShiftType '{shiftTypeName}' already exists.");

            var oldValueJson = JsonSerializer.Serialize(entity);

            entity.ShiftTypeName = shiftTypeName;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _context.Database.BeginTransactionAsync(ct);
            await _masterRepository.UpdateAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(ShiftType),
                entity.ShiftTypeId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(entity),
                "ShiftType Updated",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            await transaction.CommitAsync(ct);
            return true;
        }

        public async Task<bool> DeleteShiftTypeAsync(int id, int userId, CancellationToken ct = default)
        {
            var entity = await _masterRepository.GetByshiftIdAsync(id, ct);
            if (entity == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _masterRepository.UpdateAsync(entity, ct);

            var auditId = await _auditRepository.AddAsync(
                nameof(ShiftType),
                entity.ShiftTypeId.ToString(),
                oldValueJson,
                JsonSerializer.Serialize(entity),
                "ShiftType marked as inactive (soft delete)",
                userId,
                ct
            );

            entity.ReasonId = auditId;
            await _masterRepository.UpdateAsync(entity, ct);

            return true;
        }


    }
}
