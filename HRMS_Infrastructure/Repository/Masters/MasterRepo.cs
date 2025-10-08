using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Masters;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using static HRMS_Infrastructure.Repository.Masters.MasterRepo;

namespace HRMS_Infrastructure.Repository.Masters
{
    public class MasterRepo : IMasterRepo
    {
        private readonly HRMSDbContext _context;
        private readonly IAuditRepository _auditRepository;
        public MasterRepo(HRMSDbContext context, IAuditRepository auditRepository)
        {
            _auditRepository = auditRepository;
            _context = context;
        }
        public async Task<IEnumerable<Role>> GetRolesAsync(short? id, string? name, Guid companyId, CancellationToken ct = default)
        {
            var query = _context.Roles
                .Where(r => r.IsActive && r.CompanyId == companyId)
                .AsQueryable();

            if (id.HasValue)
                query = query.Where(r => r.RoleId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(r => r.RoleName==name);
            query = query.OrderByDescending(r => r.CreatedAt);

            return await query.ToListAsync(ct);
        }


        public async Task<Role?> GetRoleByIdAsync(short id, CancellationToken ct = default)
        {
            return await _context.Roles.FindAsync(new object[] { id }, ct);
        }

        public async Task<Role> AddRoleAsync(Role role, CancellationToken ct = default)
        {
            if (role == null)
                throw new ArgumentNullException(nameof(role));

            await _context.Roles.AddAsync(role, ct);
            await _context.SaveChangesAsync(ct);

            return role;
        }
        public async Task UpdateRoleAsync(Role role, CancellationToken ct = default)
        {
            _context.Roles.Update(role);
            await _context.SaveChangesAsync(ct);
        }
        public async Task DeleteRoleAsync(Role role, CancellationToken ct = default)
        {
            _context.Roles.Update(role);
            await _context.SaveChangesAsync(ct);
        }
        public async Task<IEnumerable<Country>> GetCountriesAsync(short? id, string? name, CancellationToken ct = default)
        {
            var query = _context.Countries.Where(c => c.IsActive).AsQueryable();

            if (id.HasValue)
                query = query.Where(c => c.CountryId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(c => c.CountryName.Contains(name));
            query = query.OrderByDescending(c => c.CreatedAt);

            return await query.ToListAsync(ct);
        }

        public async Task<Country?> GetCountryByIdAsync(short id, CancellationToken ct = default)
        {
            return await _context.Countries.FindAsync(new object[] { id }, ct);
        }

        public async Task<Country> AddCountryAsync(Country country, CancellationToken ct = default)
        {
            await _context.Countries.AddAsync(country, ct);
            await _context.SaveChangesAsync(ct);
            return country;
        }

        public async Task UpdateCountryAsync(Country country, CancellationToken ct = default)
        {
            _context.Countries.Update(country);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteCountryAsync(Country country, CancellationToken ct = default)
        {
            _context.Countries.Update(country);
            await _context.SaveChangesAsync(ct);
        }


        public async Task<IEnumerable<State>> GetStatesAsync(short? id, string? name, short? countryId, CancellationToken ct = default)
        {
            // Start with base query (only active states)
            var query = _context.States
                .Include(s => s.Country) // Include related country for DTO mapping
                .Where(s => s.IsActive)
                .AsQueryable();

            // Filter by StateId
            if (id.HasValue)
                query = query.Where(s => s.StateId == id.Value);

            // Filter by StateName
            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(s => s.StateName.Contains(name));

            // Filter by CountryId
            if (countryId.HasValue && countryId > 0)
                query = query.Where(s => s.CountryId == countryId.Value);

            // Sort results
            query = query.OrderByDescending(s => s.CreatedAt);

            // Execute query
            return await query.ToListAsync(ct);
        }

        public async Task<State?> GetStateByIdAsync(short id, CancellationToken ct = default)
        {
            return await _context.States.FindAsync(new object[] { id }, ct);
        }

        public async Task<State> AddStateAsync(State state, CancellationToken ct = default)
        {
            await _context.States.AddAsync(state, ct);
            await _context.SaveChangesAsync(ct);
            return state;
        }

        public async Task UpdateStateAsync(State state, CancellationToken ct = default)
        {
            _context.States.Update(state);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteStateAsync(State state, CancellationToken ct = default)
        {
            _context.States.Update(state); // soft delete handled in service
            await _context.SaveChangesAsync(ct);
        }


        public async Task<IEnumerable<City>> GetCitiesAsync(short? stateId, string? name, CancellationToken ct = default)
{
    var query = _context.Cities
                        .Include(c => c.State)
                        .ThenInclude(s => s.Country) // Include Country
                        .Where(c => c.IsActive)
                        .AsQueryable();

    if (stateId.HasValue)
        query = query.Where(c => c.StateId == stateId.Value);

    if (!string.IsNullOrWhiteSpace(name))
        query = query.Where(c => c.CityName.Contains(name));

    query = query.OrderByDescending(c => c.CreatedAt);

    return await query.ToListAsync(ct);
}



        public async Task<City?> GetCityByIdAsync(short id, CancellationToken ct = default)
        {
            return await _context.Cities.FindAsync(new object[] { id }, ct);
        }

        public async Task<City> AddCityAsync(City city, CancellationToken ct = default)
        {
            await _context.Cities.AddAsync(city, ct);
            await _context.SaveChangesAsync(ct);
            return city;
        }

        public async Task UpdateCityAsync(City city, CancellationToken ct = default)
        {
            _context.Cities.Update(city);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteCityAsync(City city, CancellationToken ct = default)
        {
            _context.Cities.Update(city);
            await _context.SaveChangesAsync(ct);
        }



        public async Task<IEnumerable<Department>> GetDepartmentsAsync(short? id, string? name, CancellationToken ct = default)
        {
            var query = _context.Departments.Where(d => d.IsActive).AsQueryable();

            if (id.HasValue)
                query = query.Where(d => d.DepartmentId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(d => d.DepartmentName.Contains(name));
            query = query.OrderByDescending(c => c.CreatedAt);

            return await query.ToListAsync(ct);
        }

        public async Task<Department?> GetDepartmentByIdAsync(short id, CancellationToken ct = default)
        {
            return await _context.Departments.FindAsync(new object[] { id }, ct);
        }

        public async Task<Department> AddDepartmentAsync(Department department, CancellationToken ct = default)
        {
            await _context.Departments.AddAsync(department, ct);
            await _context.SaveChangesAsync(ct);
            return department;
        }

        public async Task UpdateDepartmentAsync(Department department, CancellationToken ct = default)
        {
            _context.Departments.Update(department);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteDepartmentAsync(Department department, CancellationToken ct = default)
        {
            _context.Departments.Update(department); // soft delete
            await _context.SaveChangesAsync(ct);
        }


        public async Task<IEnumerable<Designation>> GetDesignationsAsync(short? id, string? name, CancellationToken ct = default)
        {
            var query = _context.Designations.AsQueryable();

            if (id.HasValue)
                query = query.Where(d => d.DesignationId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(d => d.DesignationName.Contains(name));
            query = query.OrderByDescending(c => c.CreatedAt);

            return await query.ToListAsync(ct);
        }

        public async Task<Designation?> GetDesignationByIdAsync(short id, CancellationToken ct = default)
        {
            return await _context.Designations.FindAsync(new object[] { id }, ct);
        }

        public async Task<Designation> AddDesignationAsync(Designation designation, CancellationToken ct = default)
        {
            await _context.Designations.AddAsync(designation, ct);
            await _context.SaveChangesAsync(ct);
            return designation;
        }

        public async Task UpdateDesignationAsync(Designation designation, CancellationToken ct = default)
        {
            _context.Designations.Update(designation);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteDesignationAsync(Designation designation, CancellationToken ct = default)
        {
            _context.Designations.Update(designation);
            await _context.SaveChangesAsync(ct);
        }



        public async Task<IEnumerable<Language>> GetLanguagesAsync(short? id, string? name, CancellationToken ct = default)
        {
            var query = _context.Set<Language>().Where(l => l.IsActive).AsQueryable();

            if (id.HasValue)
                query = query.Where(l => l.LanguageId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(l => l.LanguageName.Contains(name));
            query = query.OrderByDescending(c => c.CreatedAt);

            return await query.ToListAsync(ct);
        }

        public async Task<Language?> GetLanguageByIdAsync(short id, CancellationToken ct = default)
        {
            return await _context.Set<Language>().FindAsync(new object[] { id }, ct);
        }

        public async Task<Language> AddLanguageAsync(Language language, CancellationToken ct = default)
        {
            await _context.Set<Language>().AddAsync(language, ct);
            await _context.SaveChangesAsync(ct);
            return language;
        }

        public async Task UpdateLanguageAsync(Language language, CancellationToken ct = default)
        {
            _context.Set<Language>().Update(language);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteLanguageAsync(Language language, CancellationToken ct = default)
        {
            _context.Set<Language>().Update(language);
            await _context.SaveChangesAsync(ct);
        }



        public async Task<IEnumerable<Team>> GetTeamsAsync(short? id, string? name, CancellationToken ct = default)
        {
            var query = _context.Set<Team>().Where(t => t.IsActive).AsQueryable();

            if (id.HasValue)
                query = query.Where(t => t.TeamId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(t => t.TeamName.Contains(name));
            query = query.OrderByDescending(c => c.CreatedAt);

            return await query.ToListAsync(ct);
        }

        public async Task<Team?> GetTeamByIdAsync(short id, CancellationToken ct = default)
        {
            return await _context.Set<Team>().FindAsync(new object[] { id }, ct);
        }

        public async Task<Team> AddTeamAsync(Team team, CancellationToken ct = default)
        {
            await _context.Set<Team>().AddAsync(team, ct);
            await _context.SaveChangesAsync(ct);
            return team;
        }

        public async Task UpdateTeamAsync(Team team, CancellationToken ct = default)
        {
            _context.Set<Team>().Update(team);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteTeamAsync(Team team, CancellationToken ct = default)
        {
            _context.Set<Team>().Update(team);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<Shift>> GetShiftsAsync(int? shiftId = null, bool? isActive = null, CancellationToken ct = default)
        {
            var query = _context.Set<Shift>().AsQueryable();

            if (shiftId.HasValue)
                query = query.Where(s => s.ShiftId == shiftId.Value);

            if (isActive.HasValue)
                query = query.Where(s => s.IsActive == isActive.Value);
            query = query.OrderByDescending(c => c.CreatedAt);

            return await query.ToListAsync(ct);
        }

        public async Task<Shift?> GetShiftByIdAsync(int shiftId, CancellationToken ct = default)
        {
            return await _context.Set<Shift>().FindAsync(new object[] { shiftId }, ct);
        }

        public async Task<Shift> AddShiftAsync(Shift shift, CancellationToken ct = default)
        {
            await _context.Set<Shift>().AddAsync(shift, ct);
            await _context.SaveChangesAsync(ct);
            return shift;
        }
        public async Task<IEnumerable<Shift>> GetShiftsAsync(int? shiftId, string shiftName, CancellationToken ct = default)
        {
            var query = _context.Shifts.AsQueryable();

            if (shiftId.HasValue)
                query = query.Where(s => s.ShiftId == shiftId.Value);

            if (!string.IsNullOrEmpty(shiftName))
                query = query.Where(s => s.ShiftName == shiftName);

            return await query.ToListAsync(ct);
        }

        public async Task UpdateShiftAsync(Shift shift, CancellationToken ct = default)
        {
            _context.Set<Shift>().Update(shift);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteShiftAsync(Shift shift, CancellationToken ct = default)
        {
            _context.Set<Shift>().Update(shift);
            await _context.SaveChangesAsync(ct);
        }
        public async Task<IEnumerable<AchievementType>> GetAchievementTypesAsync(int? id = null, string? typeName = null, CancellationToken ct = default)
        {
            var query = _context.Set<AchievementType>().AsQueryable();

            if (id.HasValue)
                query = query.Where(a => a.AchievementTypeId == id.Value);

            if (!string.IsNullOrWhiteSpace(typeName))
                query = query.Where(a => a.TypeName.ToLower().Contains(typeName.ToLower()));

            query = query.Where(a => a.IsActive);
            query = query.OrderByDescending(c => c.CreatedAt);

            return await query.ToListAsync(ct);
        }

        public async Task<AchievementType?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Set<AchievementType>().FindAsync(new object[] { id }, ct);
        }

        public async Task<AchievementType> AddAsync(AchievementType entity, CancellationToken ct = default)
        {
            await _context.Set<AchievementType>().AddAsync(entity, ct);
            await _context.SaveChangesAsync(ct);
            return entity;
        }

        public async Task UpdateAsync(AchievementType entity, CancellationToken ct = default)
        {
            _context.Set<AchievementType>().Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(AchievementType entity, CancellationToken ct = default)
        {
            _context.Set<AchievementType>().Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<Menu>> GetMenusAsync(int? id = null, CancellationToken ct = default)
        {
            var query = _context.Set<Menu>()
                                .Where(m => m.IsActive)
                                .Include(m => m.InverseMenuParent)
                                .AsQueryable();

            if (id.HasValue)
                return await query.Where(m => m.MenuId == id.Value).ToListAsync(ct);
            query = query.OrderByDescending(c => c.CreatedAt);


            return await query.ToListAsync(ct);
        }

        public async Task<Menu?> GetByMenuIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Set<Menu>().FindAsync(new object[] { id }, ct);
        }

        public async Task AddAsync(Menu entity, CancellationToken ct = default)
        {
            _context.Set<Menu>().Add(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(Menu entity, CancellationToken ct = default)
        {
            _context.Set<Menu>().Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Menu entity, CancellationToken ct = default)
        {
            _context.Set<Menu>().Update(entity);
            await _context.SaveChangesAsync(ct);
        }
       
            public async Task<IEnumerable<MenuTransaction>> GetAsync(long? id = null, short? roleId = null, CancellationToken ct = default)
            {
                var query = _context.Set<MenuTransaction>().AsQueryable();

                if (id.HasValue)
                    query = query.Where(mt => mt.MenuTransactionId == id.Value);

                if (roleId.HasValue)
                    query = query.Where(mt => mt.RoleId == roleId.Value);
            query = query.OrderByDescending(c => c.CreatedAt);

            return await query.ToListAsync(ct);
            }
        public async Task<IEnumerable<GetMenusDto>> GetMenusByIdsAsync(IEnumerable<int> menuIds, CancellationToken ct = default)
        {
            if (menuIds == null || !menuIds.Any())
                return Enumerable.Empty<GetMenusDto>();

            return await _context.Menus
                .Where(m => menuIds.Contains(m.MenuId) && m.IsActive)
                .Select(m => new GetMenusDto
                {
                    MenuId = m.MenuId,
                    MenuName = m.MenuName,
                    Path = m.Path
                })
                .ToListAsync(ct);
        }
        public async Task AddAsync(MenuTransaction entity, CancellationToken ct = default)
            {
                _context.Set<MenuTransaction>().Add(entity);
                await _context.SaveChangesAsync(ct);
            }

            public async Task UpdateAsync(MenuTransaction entity, CancellationToken ct = default)
            {
                _context.Set<MenuTransaction>().Update(entity);
                await _context.SaveChangesAsync(ct);
            }

            public async Task DeleteAsync(MenuTransaction entity, CancellationToken ct = default)
            {
                // Soft delete should be handled in the service
                _context.Set<MenuTransaction>().Update(entity);
                await _context.SaveChangesAsync(ct);
            }
           
        public async Task AddAsync(MasterMetum entity, CancellationToken ct = default)
        {
            _context.Set<MasterMetum>().Add(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(MasterMetum entity, CancellationToken ct = default)
        {
            _context.Set<MasterMetum>().Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(MasterMetum entity, CancellationToken ct = default)
        {
            // just DB save, logic in service
            _context.Set<MasterMetum>().Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<MasterMetum?> GetByMasterIdAsync(short id, CancellationToken ct = default)
        {
            return await _context.Set<MasterMetum>().FindAsync(new object[] { id }, ct);
        }

        public async Task<IEnumerable<MasterMetum>> GetMasterMetaAsync(short? id = null, string? name = null, CancellationToken ct = default)
        {
            var query = _context.Set<MasterMetum>().AsQueryable();
            if (id.HasValue) query = query.Where(m => m.MasterId == id.Value);
            if (!string.IsNullOrWhiteSpace(name)) query = query.Where(m => m.MasterName.Contains(name));
            query = query.OrderByDescending(c => c.CreatedAt);
            return await query.ToListAsync(ct);
        }



        public async Task<IEnumerable<ShiftType>> GetShiftTypesAsync(int? id, string? name, CancellationToken ct = default)
        {
            var query = _context.Set<ShiftType>().Where(s => s.IsActive).AsQueryable();

            if (id.HasValue)
                query = query.Where(s => s.ShiftTypeId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(s => s.ShiftTypeName.Contains(name));
            query = query.OrderByDescending(c => c.CreatedAt);

            return await query.ToListAsync(ct);
        }

        public async Task<ShiftType?> GetByshiftIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.Set<ShiftType>().FindAsync(new object[] { id }, ct);
        }

        public async Task AddAsync(ShiftType entity, CancellationToken ct = default)
        {
            _context.Set<ShiftType>().Add(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateAsync(ShiftType entity, CancellationToken ct = default)
        {
            _context.Set<ShiftType>().Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(ShiftType entity, CancellationToken ct = default)
        {
            _context.Set<ShiftType>().Update(entity);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<ApproveCheckList>> GetApproveCheckListsAsync(
    short? id,
    string? name,
    Guid companyId,
    CancellationToken ct = default)
        {
            var query = _context.ApproveCheckLists
                .Where(c => c.IsActive && c.CompanyId == companyId)
                .AsQueryable();

            if (id.HasValue)
                query = query.Where(c => c.ApproveCheckListId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(c => c.CheckListName.Contains(name));

            return await query.ToListAsync(ct);
        }

        public async Task<ApproveCheckList?> GetApproveCheckListByIdAsync(
            short id,
            CancellationToken ct = default)
        {
            return await _context.ApproveCheckLists.FindAsync(new object[] { id }, ct);
        }

        public async Task<ApproveCheckList> AddApproveCheckListAsync(
            ApproveCheckList checkList,
            CancellationToken ct = default)
        {
            if (checkList == null)
                throw new ArgumentNullException(nameof(checkList));

            await _context.ApproveCheckLists.AddAsync(checkList, ct);
            await _context.SaveChangesAsync(ct);

            return checkList;
        }

        public async Task UpdateApproveCheckListAsync(
            ApproveCheckList checkList,
            CancellationToken ct = default)
        {
            _context.ApproveCheckLists.Update(checkList);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteApproveCheckListAsync(
            ApproveCheckList checkList,
            CancellationToken ct = default)
        {
           
            _context.ApproveCheckLists.Update(checkList);
            await _context.SaveChangesAsync(ct);
        }
        public async Task<ApproveCheckList> GetApproveCheckListByAction(string action, CancellationToken cancellationToken)
        {
            return await _context.ApproveCheckLists.FirstOrDefaultAsync(s => s.CheckListName == action, cancellationToken);
        }
    }

}

