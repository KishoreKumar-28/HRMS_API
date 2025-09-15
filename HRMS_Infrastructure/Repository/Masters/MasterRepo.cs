using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Masters;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace HRMS_Infrastructure.Repository.Masters
{
    public class MasterRepo : IMasterRepo
    {
        private readonly HRMSDbContext _context;

        public MasterRepo(HRMSDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Role>> GetRolesAsync(short? id, string? name, CancellationToken ct = default)
        {
            var query = _context.Roles
                                .Where(r => r.IsActive == true)
                                .AsQueryable();

            if (id.HasValue)
                query = query.Where(r => r.RoleId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(r => r.RoleName.Contains(name));

            return await query.ToListAsync(ct);
        }

        public async Task AddRoleAsync(string roleName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                throw new ArgumentException("RoleName cannot be null or empty.", nameof(roleName));

            var role = new Role
            {
                RoleName = roleName,
                IsActive = true,
               
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Roles.AddAsync(role, ct);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(role);

            var reason = new AuditLog
            {
                TableName = nameof(Role),
                RecordId = role.RoleId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "Role Created",
                EditBy = userId,            // use UID
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            role.ReasonId = reason.AuditId;
            _context.Roles.Update(role);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> UpdateRoleAsync(short id, string roleName, int userId, CancellationToken ct = default)
        {
            var role = await _context.Set<Role>().FindAsync(new object[] { id }, ct);
            if (role == null || string.IsNullOrWhiteSpace(roleName))
                return false;

            var oldValueJson = JsonSerializer.Serialize(role);

            role.RoleName = roleName;
            role.EditedBy = userId;
            role.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(role);

            var reason = new AuditLog
            {
                TableName = nameof(Role),
                RecordId = role.RoleId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Role Updated",
                EditBy = userId,           
                EditedAt = DateTime.UtcNow
            };

            _context.Set<AuditLog>().Add(reason);
            await _context.SaveChangesAsync();

            // Update ReasonId on Role
            role.ReasonId = reason.AuditId;
            _context.Set<Role>().Update(role);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> DeleteRoleAsync(short id, int userId, CancellationToken ct = default)
        {
            var role = await _context.Set<Role>().FindAsync(new object[] { id }, ct);
            if (role == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(role);

            role.IsActive = false;
            role.EditedBy = userId;
            role.EditedAt = DateTime.UtcNow;

            _context.Set<Role>().Update(role);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(role);

            var reason = new AuditLog
            {
                TableName = nameof(Role),
                RecordId = role.RoleId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Role marked as inactive (soft delete)",
                EditBy = userId,           // use UID
                EditedAt = DateTime.UtcNow
            };

            _context.Set<AuditLog>().Add(reason);
            await _context.SaveChangesAsync();

            role.ReasonId = reason.AuditId;
            _context.Set<Role>().Update(role);
            await _context.SaveChangesAsync(ct);

            return true;
        }


        public async Task<IEnumerable<Country>> GetCountriesAsync(short? id, string? name, CancellationToken ct = default)
        {
            var query = _context.Countries
                                .Where(c => c.IsActive == true)
                                .AsQueryable();

            if (id.HasValue)
                query = query.Where(c => c.CountryId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(c => c.CountryName.Contains(name));

            return await query.ToListAsync(ct);
        }

        public async Task AddCountryAsync(string countryName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(countryName))
                throw new ArgumentException("CountryName cannot be null or empty.", nameof(countryName));

            var country = new Country
            {
                CountryName = countryName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Countries.AddAsync(country, ct);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(country);

            var reason = new AuditLog
            {
                TableName = nameof(Country),
                RecordId = country.CountryId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "Country Created",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            country.ReasonId = reason.AuditId;
            _context.Countries.Update(country);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> UpdateCountryAsync(short id, string countryName, int userId, CancellationToken ct = default)
        {
            var country = await _context.Set<Country>().FindAsync(new object[] { id }, ct);
            if (country == null || string.IsNullOrWhiteSpace(countryName))
                return false;

            var oldValueJson = JsonSerializer.Serialize(country);

            country.CountryName = countryName;
            country.EditedBy = userId;
            country.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(country);

            var reason = new AuditLog
            {
                TableName = nameof(Country),
                RecordId = country.CountryId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Country Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            country.ReasonId = reason.AuditId;
            _context.Countries.Update(country);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> DeleteCountryAsync(short id, int userId, CancellationToken ct = default)
        {
            var country = await _context.Set<Country>().FindAsync(new object[] { id }, ct);
            if (country == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(country);

            country.IsActive = false;
            country.EditedBy = userId;
            country.EditedAt = DateTime.UtcNow;

            _context.Countries.Update(country);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(country);

            var reason = new AuditLog
            {
                TableName = nameof(Country),
                RecordId = country.CountryId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Country marked as inactive (soft delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            country.ReasonId = reason.AuditId;
            _context.Countries.Update(country);
            await _context.SaveChangesAsync(ct);

            return true;
        }



        public async Task<IEnumerable<State>> GetStatesAsync(short? id, string? name, CancellationToken ct = default)
        {
            var query = _context.States
                                .Where(s => s.IsActive == true)
                                .AsQueryable();

            if (id.HasValue)
                query = query.Where(s => s.StateId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(s => s.StateName.Contains(name));

            return await query.ToListAsync(ct);
        }

        public async Task AddStateAsync(string stateName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(stateName))
                throw new ArgumentException("StateName cannot be null or empty.", nameof(stateName));

            var state = new State
            {
                StateName = stateName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.States.Add(state);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(state);

            var reason = new AuditLog
            {
                TableName = nameof(State),
                RecordId = state.StateId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "State Created",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            state.ReasonId = reason.AuditId;
            _context.States.Update(state);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> UpdateStateAsync(short id, string stateName, int userId, CancellationToken ct = default)
        {
            var state = await _context.Set<State>().FindAsync(new object[] { id }, ct);
            if (state == null || string.IsNullOrWhiteSpace(stateName))
                return false;

            var oldValueJson = JsonSerializer.Serialize(state);

            state.StateName = stateName;
            state.EditedBy = userId;
            state.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(state);

            var reason = new AuditLog
            {
                TableName = nameof(State),
                RecordId = state.StateId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "State Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            state.ReasonId = reason.AuditId;
            _context.States.Update(state);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> DeleteStateAsync(short id, int userId, CancellationToken ct = default)
        {
            var state = await _context.Set<State>().FindAsync(new object[] { id }, ct);
            if (state == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(state);

            state.IsActive = false;
            state.EditedAt = DateTime.UtcNow;
            state.EditedBy = userId;

            _context.States.Update(state);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(state);

            var reason = new AuditLog
            {
                TableName = nameof(State),
                RecordId = state.StateId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "State marked as inactive (soft delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            state.ReasonId = reason.AuditId;
            _context.States.Update(state);
            await _context.SaveChangesAsync(ct);

            return true;
        }


        public async Task<IEnumerable<City>> GetCitiesAsync(short? id, string? name, CancellationToken ct = default)
        {
            var query = _context.Cities
                                .Where(s => s.IsActive == true)
                                .AsQueryable();

            if (id.HasValue)
                query = query.Where(c => c.CityId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(c => c.CityName.Contains(name));

            return await query.ToListAsync(ct);
        }

        public async Task AddCityAsync(string cityName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(cityName))
                throw new ArgumentException("CityName cannot be null or empty.", nameof(cityName));

            var city = new City
            {
                CityName = cityName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Cities.AddAsync(city, ct);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(city);

            var reason = new AuditLog
            {
                TableName = nameof(City),
                RecordId = city.CityId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "City Created",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            city.ReasonId = reason.AuditId;
            _context.Cities.Update(city);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> UpdateCityAsync(short id, string cityName, int userId, CancellationToken ct = default)
        {
            var city = await _context.Set<City>().FindAsync(new object[] { id }, ct);
            if (city == null || string.IsNullOrWhiteSpace(cityName))
                return false;

            var oldValueJson = JsonSerializer.Serialize(city);

            city.CityName = cityName;
            city.EditedBy = userId;
            city.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(city);

            var reason = new AuditLog
            {
                TableName = nameof(City),
                RecordId = city.CityId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "City Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            city.ReasonId = reason.AuditId;
            _context.Cities.Update(city);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> DeleteCityAsync(short id, int userId, CancellationToken ct = default)
        {
            var city = await _context.Set<City>().FindAsync(new object[] { id }, ct);
            if (city == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(city);

            city.IsActive = false;
            city.EditedAt = DateTime.UtcNow;
            city.EditedBy = userId;

            _context.Cities.Update(city);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(city);

            var reason = new AuditLog
            {
                TableName = nameof(City),
                RecordId = city.CityId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "City marked as inactive (soft delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            city.ReasonId = reason.AuditId;
            _context.Cities.Update(city);
            await _context.SaveChangesAsync(ct);

            return true;
        }


    
        public async Task<IEnumerable<Department>> GetDepartmentsAsync(short? id, string? name, CancellationToken ct = default)
        {
            var query = _context.Departments
                                .Where(d => d.IsActive)
                                .AsQueryable();

            if (id.HasValue)
                query = query.Where(d => d.DepartmentId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(d => d.DepartmentName.Contains(name));

            return await query.ToListAsync(ct);
        }

        public async Task AddDepartmentAsync(string departmentName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(departmentName))
                throw new ArgumentException("DepartmentName cannot be null or empty.", nameof(departmentName));

            var department = new Department
            {
                DepartmentName = departmentName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Departments.Add(department);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(department);

            var reason = new AuditLog
            {
                TableName = nameof(Department),
                RecordId = department.DepartmentId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "Department Created",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            department.ReasonId = reason.AuditId;
            _context.Departments.Update(department);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> UpdateDepartmentAsync(short id, string departmentName, int userId, CancellationToken ct = default)
        {
            var department = await _context.Departments.FindAsync(new object[] { id }, ct);
            if (department == null || string.IsNullOrWhiteSpace(departmentName))
                return false;

            var oldValueJson = JsonSerializer.Serialize(department);

            department.DepartmentName = departmentName;
            department.EditedBy = userId;
            department.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(department);

            var reason = new AuditLog
            {
                TableName = nameof(Department),
                RecordId = department.DepartmentId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Department Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            department.ReasonId = reason.AuditId;
            _context.Departments.Update(department);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> DeleteDepartmentAsync(short id, int userId, CancellationToken ct = default)
        {
            var department = await _context.Departments.FindAsync(new object[] { id }, ct);
            if (department == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(department);

            department.IsActive = false;
            department.EditedAt = DateTime.UtcNow;
            department.EditedBy = userId;

            _context.Departments.Update(department);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(department);

            var reason = new AuditLog
            {
                TableName = nameof(Department),
                RecordId = department.DepartmentId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Department marked as inactive (soft delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            department.ReasonId = reason.AuditId;
            _context.Departments.Update(department);
            await _context.SaveChangesAsync(ct);

            return true;
        }


        public async Task<IEnumerable<Designation>> GetDesignationsAsync(short? id, string? name, CancellationToken ct = default)
        {
            var query = _context.Designations
                                .Where(d => d.IsActive)
                                .AsQueryable();

            if (id.HasValue)
                query = query.Where(d => d.DesignationId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(d => d.DesignationName.Contains(name));

            return await query.ToListAsync(ct);
        }

        public async Task AddDesignationAsync(string designationName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(designationName))
                throw new ArgumentException("DesignationName cannot be null or empty.", nameof(designationName));

            var designation = new Designation
            {
                DesignationName = designationName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Designations.Add(designation);
            await _context.SaveChangesAsync();

            var newValueJson = JsonSerializer.Serialize(designation);

            var reason = new AuditLog
            {
                TableName = nameof(Designation),
                RecordId = designation.DesignationId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "Designation Created",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            designation.ReasonId = reason.AuditId;
            _context.Designations.Update(designation);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateDesignationAsync(short id, string designationName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(designationName))
                return false;

            var designation = await _context.Designations.FindAsync(new object[] { id }, ct);
            if (designation == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(designation);

            designation.DesignationName = designationName;
            designation.EditedBy = userId;
            designation.EditedAt = DateTime.UtcNow;

            var newValueJson = JsonSerializer.Serialize(designation);

            var reason = new AuditLog
            {
                TableName = nameof(Designation),
                RecordId = designation.DesignationId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Designation Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            designation.ReasonId = reason.AuditId;
            _context.Designations.Update(designation);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> DeleteDesignationAsync(short id, int userId, CancellationToken ct = default)
        {
            var designation = await _context.Designations.FindAsync(new object[] { id }, ct);
            if (designation == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(designation);

            designation.IsActive = false;
            designation.EditedBy = userId;
            designation.EditedAt = DateTime.UtcNow;

            var newValueJson = JsonSerializer.Serialize(designation);

            var reason = new AuditLog
            {
                TableName = nameof(Designation),
                RecordId = designation.DesignationId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Designation marked as inactive (soft delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            designation.ReasonId = reason.AuditId;
            _context.Designations.Update(designation);
            await _context.SaveChangesAsync(ct);

            return true;
        }



        public async Task<IEnumerable<Language>> GetLanguagesAsync(short? id, string? name, CancellationToken ct = default)
        {
            var query = _context.Languages.Where(s => s.IsActive).AsQueryable();

            if (id.HasValue)
                query = query.Where(l => l.LanguageId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(l => l.LanguageName.Contains(name));

            return await query.ToListAsync(ct);
        }

        public async Task AddLanguageAsync(string languageName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(languageName))
                throw new ArgumentException("LanguageName cannot be null or empty.", nameof(languageName));

            var language = new Language
            {
                LanguageName = languageName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Languages.Add(language);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(language);

            var reason = new AuditLog
            {
                TableName = nameof(Language),
                RecordId = language.LanguageId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "Language Created",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            language.ReasonId = reason.AuditId;
            _context.Languages.Update(language);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> UpdateLanguageAsync(short id, string languageName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(languageName))
                return false;

            var language = await _context.Languages.FindAsync(new object[] { id }, ct);
            if (language == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(language);
            var newValueJson = JsonSerializer.Serialize(language);
            language.LanguageName = languageName;
            language.EditedBy = userId;
            language.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = nameof(Language),
                RecordId = language.LanguageId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Language Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            language.ReasonId = reason.AuditId;
            _context.Languages.Update(language);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> DeleteLanguageAsync(short id, int userId, CancellationToken ct = default)
        {
            var language = await _context.Languages.FindAsync(new object[] { id }, ct);
            if (language == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(language);
            var newValueJson = JsonSerializer.Serialize(language);
            language.IsActive = false;
            language.EditedBy = userId;
            language.EditedAt = DateTime.UtcNow;

            _context.Languages.Update(language);
            await _context.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = nameof(Language),
                RecordId = language.LanguageId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Language marked as inactive (soft delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            language.ReasonId = reason.AuditId;
            _context.Languages.Update(language);
            await _context.SaveChangesAsync(ct);

            return true;
        }



        public async Task<IEnumerable<Team>> GetTeamsAsync(short? id, string? name, CancellationToken ct = default)
        {
            var query = _context.Teams.Where(s => s.IsActive).AsQueryable();

            if (id.HasValue)
                query = query.Where(t => t.TeamId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(t => t.TeamName.Contains(name));

            return await query.ToListAsync(ct);
        }

        public async Task AddTeamAsync(string teamName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(teamName))
                throw new ArgumentException("TeamName cannot be null or empty.", nameof(teamName));

            var team = new Team
            {
                TeamName = teamName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Teams.Add(team);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(team);

            var reason = new AuditLog
            {
                TableName = nameof(Team),
                RecordId = team.TeamId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "Team Created",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            team.ReasonId = reason.AuditId;
            _context.Teams.Update(team);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> UpdateTeamAsync(short id, string teamName, int userId, CancellationToken ct = default)
        {
            var team = await _context.Teams.FindAsync(new object[] { id }, ct);
            if (team == null || string.IsNullOrWhiteSpace(teamName))
                return false;

            var oldValueJson = JsonSerializer.Serialize(team);

            team.TeamName = teamName;
            team.EditedBy = userId;
            team.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(team);

            var reason = new AuditLog
            {
                TableName = nameof(Team),
                RecordId = team.TeamId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Team Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            team.ReasonId = reason.AuditId;
            _context.Teams.Update(team);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> DeleteTeamAsync(short id, int userId, CancellationToken ct = default)
        {
            var team = await _context.Teams.FindAsync(new object[] { id }, ct);
            if (team == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(team);

            team.IsActive = false;
            team.EditedBy = userId;
            team.EditedAt = DateTime.UtcNow;

            _context.Teams.Update(team);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(team);

            var reason = new AuditLog
            {
                TableName = nameof(Team),
                RecordId = team.TeamId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Team marked as inactive (soft delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            team.ReasonId = reason.AuditId;
            _context.Teams.Update(team);
            await _context.SaveChangesAsync(ct);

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
            _context.Shifts.Add(entity);
            await _context.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = "Shift",
                RecordId = entity.ShiftId.ToString(),
                OldValue = null,
                NewValue = JsonSerializer.Serialize(entity),
                AuditInfo = "Created new shift record",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(ct);

            entity.ReasonId = reason.AuditId;
            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return true;
        }

        public async Task<bool> UpdateShiftAsync(ShiftUpdateDto dto, int userId, CancellationToken ct = default)
        {
            var entity = await _context.Shifts.FindAsync(dto.ShiftId);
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
            await _context.SaveChangesAsync(ct);

            var newSnapshot = JsonSerializer.Serialize(entity);

            var reason = new AuditLog
            {
                TableName = "Shift",
                RecordId = entity.ShiftId.ToString(),
                OldValue = oldSnapshot,
                NewValue = newSnapshot,
                AuditInfo = dto.ReasonToEdit ?? "Updated shift record",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(ct);

            entity.ReasonId = reason.AuditId;
            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return true;
        }

        public async Task<bool> DeleteShiftAsync(int shiftId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            var entity = await _context.Shifts.FindAsync(shiftId);
            if (entity == null) throw new KeyNotFoundException($"Shift record {shiftId} not found.");

            var oldSnapshot = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = deletedBy;
            entity.EditedAt = DateTime.UtcNow;

            using var transaction = await _context.Database.BeginTransactionAsync(ct);
            await _context.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = "Shift",
                RecordId = entity.ShiftId.ToString(),
                OldValue = oldSnapshot,
                NewValue = JsonSerializer.Serialize(entity),
                AuditInfo = reasonText ?? "Soft deleted shift record",
                EditBy = deletedBy,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync(ct);

            entity.ReasonId = reason.AuditId;
            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return true;
        }
        public async Task<IEnumerable<AchievementType>> GetAchievementTypesAsync(int? id, string? typeName, CancellationToken ct = default)
        {
            var query = _context.Set<AchievementType>().Where(a => a.IsActive == true).AsQueryable();

            if (id.HasValue)
                query = query.Where(a => a.AchievementTypeId == id.Value);

            if (!string.IsNullOrWhiteSpace(typeName))
                query = query.Where(a => a.TypeName.ToLower().Contains(typeName.ToLower()));

            return await query.ToListAsync(ct);
        }

        public async Task AddAchievementTypeAsync(string typeName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                throw new ArgumentException("TypeName cannot be null or empty.", nameof(typeName));

            var achievementType = new AchievementType
            {
                TypeName = typeName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Set<AchievementType>().Add(achievementType);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(achievementType);

            var reason = new AuditLog
            {
                TableName = nameof(AchievementType),
                RecordId = achievementType.AchievementTypeId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "Achievement Type Created",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            achievementType.ReasonId = reason.AuditId;
            _context.AchievementTypes.Update(achievementType);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAchievementTypeAsync(int id, string typeName, int userId, CancellationToken ct = default)
        {
            var achievementType = await _context.Set<AchievementType>().FindAsync(new object[] { id }, ct);
            if (achievementType == null || string.IsNullOrWhiteSpace(typeName))
                return false;

            var oldValueJson = JsonSerializer.Serialize(achievementType);

            achievementType.TypeName = typeName;
            achievementType.EditedBy = userId;
            achievementType.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(achievementType);

            var reason = new AuditLog
            {
                TableName = nameof(AchievementType),
                RecordId = achievementType.AchievementTypeId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Achievement Type Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            achievementType.ReasonId = reason.AuditId;
            _context.AchievementTypes.Update(achievementType);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAchievementTypeAsync(int id, int userId, CancellationToken ct = default)
        {
            var achievementType = await _context.Set<AchievementType>().FindAsync(new object[] { id }, ct);
            if (achievementType == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(achievementType);

            achievementType.IsActive = false;
            achievementType.EditedBy = userId;
            achievementType.EditedAt = DateTime.UtcNow;

            _context.Set<AchievementType>().Update(achievementType);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(achievementType);

            var reason = new AuditLog
            {
                TableName = nameof(AchievementType),
                RecordId = achievementType.AchievementTypeId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Achievement Type marked as inactive (soft delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            achievementType.ReasonId = reason.AuditId;
            _context.AchievementTypes.Update(achievementType);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<GetMenuDto>> GetMenusAsync(int? id, CancellationToken ct = default)
        {
            var query = _context.Menus
                .Where(m => m.IsActive)
                .Include(m => m.InverseMenuParent)
                .AsQueryable();

            if (id.HasValue)
            {
                var targetMenu = await query.FirstOrDefaultAsync(m => m.MenuId == id.Value, ct);
                if (targetMenu == null) return Enumerable.Empty<GetMenuDto>();
                return new List<GetMenuDto> { BuildMenuDto(targetMenu) };
            }

            var menus = await query.ToListAsync(ct);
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

            var menu = new Menu
            {
                MenuName = menuDto.MenuName,
                Path = menuDto.Path,
                MenuParentId = menuDto.ParentId,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Menus.Add(menu);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(menu);

            var reason = new AuditLog
            {
                TableName = nameof(Menu),
                RecordId = menu.MenuId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "Menu Created",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            menu.ReasonId = reason.AuditId;
            _context.Menus.Update(menu);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> UpdateMenuAsync(int id, MenuDto menuDto, int userId, CancellationToken ct = default)
        {
            var menu = await _context.Menus.FindAsync(new object[] { id }, ct);
            if (menu == null || string.IsNullOrWhiteSpace(menuDto.MenuName))
                return false;

            var oldValueJson = JsonSerializer.Serialize(menu);

            menu.MenuName = menuDto.MenuName;
            menu.Path = menuDto.Path;
            menu.MenuParentId = menuDto.ParentId;
            menu.EditedBy = userId;
            menu.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(menu);

            var reason = new AuditLog
            {
                TableName = nameof(Menu),
                RecordId = menu.MenuId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Menu Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            // Link ReasonId to menu
            menu.ReasonId = reason.AuditId;
            _context.Menus.Update(menu);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> DeleteMenuAsync(int id, int userId, CancellationToken ct = default)
        {
            var menu = await _context.Menus.FindAsync(new object[] { id }, ct);
            if (menu == null) return false;

            var oldValueJson = JsonSerializer.Serialize(menu);

            menu.IsActive = false;
            menu.EditedBy = userId;
            menu.UpdatedAt = DateTime.UtcNow;

            _context.Menus.Update(menu);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(menu);

            var reason = new AuditLog
            {
                TableName = nameof(Menu),
                RecordId = menu.MenuId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Menu marked as inactive (soft delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            menu.ReasonId = reason.AuditId;
            _context.Menus.Update(menu);
            await _context.SaveChangesAsync(ct);

            return true;
        }
        public async Task<IEnumerable<MenuTransactionDtos>> GetMenuTransactionsAsync(long? id = null, short? roleId = null, CancellationToken ct = default)
        {
            var query = _context.MenuTransactions
                .Where(mt => mt.IsActive == true)
                .AsQueryable();

            if (id.HasValue)
                query = query.Where(mt => mt.MenuTransactionId == id.Value);

            if (roleId.HasValue)
                query = query.Where(mt => mt.RoleId == roleId.Value);

            var menuTransactions = await query.ToListAsync(ct);
            return menuTransactions.Select(mt => new MenuTransactionDtos
            {
                RoleId = mt.RoleId,
                Menus = JsonSerializer.Deserialize<List<MenuPermissionDto>>(mt.MenuId ?? "[]") ?? new List<MenuPermissionDto>(),
                MenuTransactionId = mt.MenuTransactionId,
                IsActive = mt.IsActive
            });
        }

        public async Task AddMenuTransactionAsync(MenuTransactionDto dto, int userId, CancellationToken ct = default)
        {
            var jsonValue = JsonSerializer.Serialize(dto.Menus);

            var menuTransaction = new MenuTransaction
            {
                RoleId = dto.RoleId,
                MenuId = jsonValue,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.MenuTransactions.Add(menuTransaction);
            await _context.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = nameof(MenuTransaction),
                RecordId = menuTransaction.MenuTransactionId.ToString(),
                OldValue = null,
                NewValue = jsonValue,
                AuditInfo = "Menu Transaction Created",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            menuTransaction.ReasonId = reason.AuditId;
            _context.MenuTransactions.Update(menuTransaction);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> UpdateMenuTransactionAsync(long id, MenuTransactionDto dto, int userId, CancellationToken ct = default)
        {
            var menuTransaction = await _context.MenuTransactions.FindAsync(new object[] { id }, ct);
            if (menuTransaction == null) return false;

            var oldValueJson = menuTransaction.MenuId;
            var newValueJson = JsonSerializer.Serialize(dto.Menus);

            menuTransaction.RoleId = dto.RoleId;
            menuTransaction.MenuId = newValueJson;
            menuTransaction.EditedBy = userId;
            menuTransaction.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var reason = new AuditLog
            {
                TableName = nameof(MenuTransaction),
                RecordId = menuTransaction.MenuTransactionId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Menu Transaction Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            menuTransaction.ReasonId = reason.AuditId;
            _context.MenuTransactions.Update(menuTransaction);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> DeleteMenuTransactionAsync(long id, int userId, CancellationToken ct = default)
        {
            var menuTransaction = await _context.MenuTransactions.FindAsync(new object[] { id }, ct);
            if (menuTransaction == null) return false;

            var oldValueJson = menuTransaction.MenuId;

            menuTransaction.IsActive = false;
            menuTransaction.EditedBy = userId;
            menuTransaction.EditedAt = DateTime.UtcNow;

            _context.MenuTransactions.Update(menuTransaction);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(menuTransaction);

            var reason = new AuditLog
            {
                TableName = nameof(MenuTransaction),
                RecordId = menuTransaction.MenuTransactionId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "Menu Transaction marked inactive (soft delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(reason);
            await _context.SaveChangesAsync();

            menuTransaction.ReasonId = reason.AuditId;
            _context.MenuTransactions.Update(menuTransaction);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        public async Task<IEnumerable<MasterMetaDto>> GetMasterMetaAsync(short? id, string? name, CancellationToken ct = default)
        {
            var query = _context.Set<MasterMetum>()
                                .Where(m => m.IsActive==true)
                                .AsQueryable();

            if (id.HasValue)
                query = query.Where(m => m.MasterId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(m => m.MasterName.Contains(name));

            return await query
                .Select(m => new MasterMetaDto
                {
                    MasterId = m.MasterId,
                    MasterName = m.MasterName,
                    ColumnName = m.ColumnName,
                    EndpointName = m.EndpointName,
                    IsActive = m.IsActive
                })
                .ToListAsync(ct);
        }

        public async Task AddMasterMetaAsync(MasterMetaInDto dto, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(dto.MasterName))
                throw new ArgumentException("MasterName cannot be null or empty.", nameof(dto.MasterName));

            var master = new MasterMetum
            {
                MasterName = dto.MasterName,
                ColumnName = dto.ColumnName,
                EndpointName = dto.EndpointName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Set<MasterMetum>().Add(master);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(master);

            var reason = new AuditLog
            {
                TableName = nameof(MasterMetum),
                RecordId = master.MasterId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "MasterMeta Created",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Set<AuditLog>().Add(reason);
            await _context.SaveChangesAsync(ct);

            master.ReasonId = reason.AuditId;
            _context.Set<MasterMetum>().Update(master);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> UpdateMasterMetaAsync(short id, MasterMetaInDto dto, int userId, CancellationToken ct = default)
        {
            var master = await _context.Set<MasterMetum>().FindAsync(new object[] { id }, ct);
            if (master == null || string.IsNullOrWhiteSpace(dto.MasterName))
                return false;

            var oldValueJson = JsonSerializer.Serialize(master);

            master.MasterName = dto.MasterName;
            master.ColumnName = dto.ColumnName;
            master.EndpointName = dto.EndpointName;
            master.EditedBy = userId;
            master.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(master);

            var reason = new AuditLog
            {
                TableName = nameof(MasterMetum),
                RecordId = master.MasterId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "MasterMeta Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Set<AuditLog>().Add(reason);
            await _context.SaveChangesAsync(ct);

            master.ReasonId = reason.AuditId;
            _context.Set<MasterMetum>().Update(master);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        public async Task<bool> DeleteMasterMetaAsync(short id, int userId, CancellationToken ct = default)
        {
            var master = await _context.Set<MasterMetum>().FindAsync(new object[] { id }, ct);
            if (master == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(master);

            master.IsActive = false;
            master.EditedBy = userId;
            master.EditedAt = DateTime.UtcNow;

            _context.Set<MasterMetum>().Update(master);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(master);

            var reason = new AuditLog
            {
                TableName = nameof(MasterMetum),
                RecordId = master.MasterId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "MasterMeta marked as inactive (soft delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Set<AuditLog>().Add(reason);
            await _context.SaveChangesAsync(ct);

            master.ReasonId = reason.AuditId;
            _context.Set<MasterMetum>().Update(master);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        public async Task<IEnumerable<ShiftType>> GetShiftTypesAsync(int? id, string? name, CancellationToken ct = default)
        {
            var query = _context.Set<ShiftType>()
                                .Where(s => s.IsActive)
                                .AsQueryable();

            if (id.HasValue)
                query = query.Where(s => s.ShiftTypeId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(s => s.ShiftTypeName.Contains(name));

            return await query.ToListAsync(ct);
        }

        // Add new ShiftType
        public async Task AddShiftTypeAsync(string shiftTypeName, int userId, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(shiftTypeName))
                throw new ArgumentException("ShiftTypeName cannot be null or empty.", nameof(shiftTypeName));

            var entity = new ShiftType
            {
                ShiftTypeName = shiftTypeName,
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Set<ShiftType>().Add(entity);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(entity);

            var reason = new AuditLog
            {
                TableName = nameof(ShiftType),
                RecordId = entity.ShiftTypeId.ToString(),
                OldValue = null,
                NewValue = newValueJson,
                AuditInfo = "ShiftType Created",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Set<AuditLog>().Add(reason);
            await _context.SaveChangesAsync(ct);

            entity.ReasonId = reason.AuditId;
            _context.Set<ShiftType>().Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        // Update existing ShiftType
        public async Task<bool> UpdateShiftTypeAsync(int id, string shiftTypeName, int userId, CancellationToken ct = default)
        {
            var entity = await _context.Set<ShiftType>().FindAsync(new object[] { id }, ct);
            if (entity == null || string.IsNullOrWhiteSpace(shiftTypeName))
                return false;

            var oldValueJson = JsonSerializer.Serialize(entity);

            entity.ShiftTypeName = shiftTypeName;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(entity);

            var reason = new AuditLog
            {
                TableName = nameof(ShiftType),
                RecordId = entity.ShiftTypeId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "ShiftType Updated",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Set<AuditLog>().Add(reason);
            await _context.SaveChangesAsync(ct);

            entity.ReasonId = reason.AuditId;
            _context.Set<ShiftType>().Update(entity);
            await _context.SaveChangesAsync(ct);

            return true;
        }

        // Soft delete ShiftType
        public async Task<bool> DeleteShiftTypeAsync(int id, int userId, CancellationToken ct = default)
        {
            var entity = await _context.Set<ShiftType>().FindAsync(new object[] { id }, ct);
            if (entity == null)
                return false;

            var oldValueJson = JsonSerializer.Serialize(entity);

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            _context.Set<ShiftType>().Update(entity);
            await _context.SaveChangesAsync(ct);

            var newValueJson = JsonSerializer.Serialize(entity);

            var reason = new AuditLog
            {
                TableName = nameof(ShiftType),
                RecordId = entity.ShiftTypeId.ToString(),
                OldValue = oldValueJson,
                NewValue = newValueJson,
                AuditInfo = "ShiftType marked as inactive (soft delete)",
                EditBy = userId,
                EditedAt = DateTime.UtcNow
            };

            _context.Set<AuditLog>().Add(reason);
            await _context.SaveChangesAsync(ct);

            entity.ReasonId = reason.AuditId;
            _context.Set<ShiftType>().Update(entity);
            await _context.SaveChangesAsync(ct);

            return true;
        }

    }

}

