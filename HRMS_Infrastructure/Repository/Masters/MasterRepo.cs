using HRMS_Domain.Context;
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
        public async Task<IEnumerable<Role>> GetRolesAsync(short? id, string? name)
        {
            var query = _context.Roles.AsQueryable();

            if (id.HasValue)
                query = query.Where(r => r.RoleId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(r => r.RoleName.Contains(name));

            return await query.ToListAsync();
        }
        public async Task AddRoleAsync(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                throw new ArgumentException("RoleName cannot be null or empty.", nameof(roleName));

            var role = new Role
            {
                RoleName = roleName,
                IsActive = true,
                AddedBy = 1,
                CreatedAt = DateTime.UtcNow
            };

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();
            var newValueJson = JsonDocument.Parse(
                JsonSerializer.Serialize(role)
            );

            var reason = new Reason
            {
                TableName = nameof(Role),
                RecordId = role.RoleId,
                OldValue = null,
                NewValue = newValueJson,
                ReasonText = "Role Created",
                EditBy = 1,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            role.ReasonId = reason.ReasonId;
            _context.Roles.Update(role);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> UpdateRoleAsync(short id, string roleName)
        {
            var role = await _context.Set<Role>().FindAsync(id);
            if (role == null || string.IsNullOrWhiteSpace(roleName))
                return false;
            var oldValueJson = JsonSerializer.SerializeToDocument(role);

            // Update role details
            role.RoleName = roleName;
            role.EditedBy = 1;
            role.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            var newValueJson = JsonSerializer.SerializeToDocument(role);

            var reason = new Reason
            {
                TableName = nameof(Role),
                RecordId = role.RoleId,
              
                OldValue = oldValueJson,
                NewValue = newValueJson,
                ReasonText = "Role Updated",
                EditBy = 1,
                EditedAt = DateTime.UtcNow
            };

            _context.Set<Reason>().Add(reason);
            await _context.SaveChangesAsync();

            // Update ReasonId on Role
            role.ReasonId = reason.ReasonId;
            _context.Set<Role>().Update(role);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> DeleteRoleAsync(short id)
        {
            var role = await _context.Set<Role>().FindAsync(id);
            if (role == null)
                return false;

           
            var oldValueJson = JsonSerializer.SerializeToDocument(role);

           
            role.IsActive = false;
            role.EditedAt = DateTime.UtcNow;
            role.EditedBy = 1;

            _context.Set<Role>().Update(role);
            await _context.SaveChangesAsync();

           
            var newValueJson = JsonSerializer.SerializeToDocument(role);

            var reason = new Reason
            {
                TableName = nameof(Role),
                RecordId = role.RoleId,
               
                OldValue = oldValueJson,
                NewValue = newValueJson,
                ReasonText = "Role marked as inactive (soft delete)",
                EditBy = 1,
                EditedAt = DateTime.UtcNow
            };

            _context.Set<Reason>().Add(reason);
            await _context.SaveChangesAsync();

            role.ReasonId = reason.ReasonId;
            _context.Set<Role>().Update(role);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<IEnumerable<Country>> GetCountriesAsync(short? id, string? name)
        {
            var query = _context.Countries.AsQueryable();

            if (id.HasValue)
                query = query.Where(c => c.CountryId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(c => c.CountryName.Contains(name));

            return await query.ToListAsync();
        }

        public async Task AddCountryAsync(string countryName)
        {
            if (string.IsNullOrWhiteSpace(countryName))
                throw new ArgumentException("CountryName cannot be null or empty.", nameof(countryName));

            var country = new Country
            {
                CountryName = countryName,
                IsActive = true,
                AddedBy = 1,
                CreatedAt = DateTime.UtcNow
            };

            _context.Countries.Add(country);
            await _context.SaveChangesAsync();

            var newValueJson = JsonSerializer.SerializeToDocument(country);

            var reason = new Reason
            {
                TableName = nameof(Country),
                RecordId = country.CountryId,
                OldValue = null,
                NewValue = newValueJson,
                ReasonText = "Country Created",
                EditBy = 1,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            country.ReasonId = reason.ReasonId;
            _context.Countries.Update(country);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateCountryAsync(short id, string countryName)
        {
            var country = await _context.Set<Country>().FindAsync(id);
            if (country == null || string.IsNullOrWhiteSpace(countryName))
                return false;

            var oldValueJson = JsonSerializer.SerializeToDocument(country);

            country.CountryName = countryName;
            country.EditedBy = 1;
            country.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var newValueJson = JsonSerializer.SerializeToDocument(country);

            var reason = new Reason
            {
                TableName = nameof(Country),
                RecordId = country.CountryId,
                OldValue = oldValueJson,
                NewValue = newValueJson,
                ReasonText = "Country Updated",
                EditBy = 1,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            country.ReasonId = reason.ReasonId;
            _context.Countries.Update(country);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteCountryAsync(short id)
        {
            var country = await _context.Set<Country>().FindAsync(id);
            if (country == null)
                return false;

            var oldValueJson = JsonSerializer.SerializeToDocument(country);

            country.IsActive = false;
            country.EditedAt = DateTime.UtcNow;
            country.EditedBy = 1;

            _context.Countries.Update(country);
            await _context.SaveChangesAsync();

            var newValueJson = JsonSerializer.SerializeToDocument(country);

            var reason = new Reason
            {
                TableName = nameof(Country),
                RecordId = country.CountryId,
                OldValue = oldValueJson,
                NewValue = newValueJson,
                ReasonText = "Country marked as inactive (soft delete)",
                EditBy = 1,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            country.ReasonId = reason.ReasonId;
            _context.Countries.Update(country);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<State>> GetStatesAsync(short? id, string? name)
        {
            var query = _context.States.AsQueryable();

            if (id.HasValue)
                query = query.Where(s => s.StateId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(s => s.StateName.Contains(name));

            return await query.ToListAsync();
        }

        public async Task AddStateAsync(string stateName)
        {
            if (string.IsNullOrWhiteSpace(stateName))
                throw new ArgumentException("StateName cannot be null or empty.", nameof(stateName));

            var state = new State
            {
                StateName = stateName,
                IsActive = true,
                AddedBy = 1,
                CreatedAt = DateTime.UtcNow
            };

            _context.States.Add(state);
            await _context.SaveChangesAsync();

            var newValueJson = JsonSerializer.SerializeToDocument(state);

            var reason = new Reason
            {
                TableName = nameof(State),
                RecordId = state.StateId,
                OldValue = null,
                NewValue = newValueJson,
                ReasonText = "State Created",
                EditBy = 1,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            state.ReasonId = reason.ReasonId;
            _context.States.Update(state);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateStateAsync(short id, string stateName)
        {
            var state = await _context.Set<State>().FindAsync(id);
            if (state == null || string.IsNullOrWhiteSpace(stateName))
                return false;

            var oldValueJson = JsonSerializer.SerializeToDocument(state);

            state.StateName = stateName;
            state.EditedBy = 1;
            state.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var newValueJson = JsonSerializer.SerializeToDocument(state);

            var reason = new Reason
            {
                TableName = nameof(State),
                RecordId = state.StateId,
                OldValue = oldValueJson,
                NewValue = newValueJson,
                ReasonText = "State Updated",
                EditBy = 1,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            state.ReasonId = reason.ReasonId;
            _context.States.Update(state);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteStateAsync(short id)
        {
            var state = await _context.Set<State>().FindAsync(id);
            if (state == null)
                return false;

            var oldValueJson = JsonSerializer.SerializeToDocument(state);

            state.IsActive = false;
            state.EditedAt = DateTime.UtcNow;
            state.EditedBy = 1;

            _context.States.Update(state);
            await _context.SaveChangesAsync();

            var newValueJson = JsonSerializer.SerializeToDocument(state);

            var reason = new Reason
            {
                TableName = nameof(State),
                RecordId = state.StateId,
                OldValue = oldValueJson,
                NewValue = newValueJson,
                ReasonText = "State marked as inactive (soft delete)",
                EditBy = 1,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            state.ReasonId = reason.ReasonId;
            _context.States.Update(state);
            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<IEnumerable<City>> GetCitiesAsync(short? id, string? name)
        {
            var query = _context.Cities.AsQueryable();

            if (id.HasValue)
                query = query.Where(c => c.CityId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(c => c.CityName.Contains(name));

            return await query.ToListAsync();
        }

        public async Task AddCityAsync(string cityName)
        {
            if (string.IsNullOrWhiteSpace(cityName))
                throw new ArgumentException("CityName cannot be null or empty.", nameof(cityName));

            var city = new City
            {
                CityName = cityName,
                IsActive = true,
                AddedBy = 1,
                CreatedAt = DateTime.UtcNow
            };

            _context.Cities.Add(city);
            await _context.SaveChangesAsync();

            var newValueJson = JsonSerializer.SerializeToDocument(city);

            var reason = new Reason
            {
                TableName = nameof(City),
                RecordId = city.CityId,
                OldValue = null,
                NewValue = newValueJson,
                ReasonText = "City Created",
                EditBy = 1,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            city.ReasonId = reason.ReasonId;
            _context.Cities.Update(city);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateCityAsync(short id, string cityName)
        {
            var city = await _context.Set<City>().FindAsync(id);
            if (city == null || string.IsNullOrWhiteSpace(cityName))
                return false;

            var oldValueJson = JsonSerializer.SerializeToDocument(city);

            city.CityName = cityName;
            city.EditedBy = 1;
            city.EditedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var newValueJson = JsonSerializer.SerializeToDocument(city);

            var reason = new Reason
            {
                TableName = nameof(City),
                RecordId = city.CityId,
                OldValue = oldValueJson,
                NewValue = newValueJson,
                ReasonText = "City Updated",
                EditBy = 1,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            city.ReasonId = reason.ReasonId;
            _context.Cities.Update(city);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteCityAsync(short id)
        {
            var city = await _context.Set<City>().FindAsync(id);
            if (city == null)
                return false;

            var oldValueJson = JsonSerializer.SerializeToDocument(city);

            city.IsActive = false;
            city.EditedAt = DateTime.UtcNow;
            city.EditedBy = 1;

            _context.Cities.Update(city);
            await _context.SaveChangesAsync();

            var newValueJson = JsonSerializer.SerializeToDocument(city);

            var reason = new Reason
            {
                TableName = nameof(City),
                RecordId = city.CityId,
                OldValue = oldValueJson,
                NewValue = newValueJson,
                ReasonText = "City marked as inactive (soft delete)",
                EditBy = 1,
                EditedAt = DateTime.UtcNow
            };

            _context.Reasons.Add(reason);
            await _context.SaveChangesAsync();

            city.ReasonId = reason.ReasonId;
            _context.Cities.Update(city);
            await _context.SaveChangesAsync();

            return true;
        }

    }

}

