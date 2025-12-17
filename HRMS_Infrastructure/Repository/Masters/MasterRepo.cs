using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Masters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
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
        public async Task<IEnumerable<Role>> GetRolesAsync(
       short? id,
       string? name,
       Guid companyId,
       string? sortOrder = "asc",
       CancellationToken ct = default)
        {
            var query = _context.Roles
                .Where(r => r.IsActive && r.CompanyId == companyId)
                .AsQueryable();

            if (id.HasValue)
                query = query.Where(r => r.RoleId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(r => r.RoleName != null &&
                                         r.RoleName.Contains(name, StringComparison.OrdinalIgnoreCase));

          
            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(r => r.RoleName)
                : query.OrderBy(r => r.RoleName);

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
        public async Task<bool> IsRoleInUseAsync(short roleId, CancellationToken ct = default)
        {
            
            var inUse = await _context.Users.AnyAsync(u => u.RoleId == roleId, ct);

           

            return inUse;
        }
        public async Task<IEnumerable<Country>> GetCountriesAsync(
     short? id,
     string? name,
     string? sortOrder = "asc",  // new parameter
     CancellationToken ct = default)
        {
            var query = _context.Countries.Where(c => c.IsActive).AsQueryable();

            if (id.HasValue)
                query = query.Where(c => c.CountryId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(c => EF.Functions.ILike(c.CountryName, $"%{name}%"));

           
            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(c => c.CountryName)
                : query.OrderBy(c => c.CountryName); // default ascending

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
        public async Task<bool> IsCountryInUseAsync(short countryId, CancellationToken ct = default)
        {
            // Check if country is used in either States or ContactAddresses
            bool isUsed = await _context.States.AnyAsync(s => s.CountryId == countryId && s.IsActive == true, ct)
                           || await _context.ContactAddresses.AnyAsync(a => a.CountryId == countryId && a.IsActive == true, ct);

            return isUsed;
        }



        public async Task<IEnumerable<State>> GetStatesAsync(
      short? id,
      string? name,
      short? countryId,
      string? sortOrder = "asc",
      CancellationToken ct = default)
        {
            var query = _context.States
                .Include(s => s.Country)
                .Where(s => s.IsActive)
                .AsQueryable();

            if (id.HasValue)
                query = query.Where(s => s.StateId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(s => EF.Functions.ILike(s.StateName, $"%{name}%"));

            if (countryId.HasValue && countryId > 0)
                query = query.Where(s => s.CountryId == countryId.Value);

            // Dynamic sorting by StateName
            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(s => s.StateName)
                : query.OrderBy(s => s.StateName); // default ascending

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

        public async Task<bool> IsStateInUseAsync(short stateId, CancellationToken ct = default)
        {
            // Check if state is referenced in either Cities or ContactAddresses
            bool isUsed = await _context.Cities.AnyAsync(c => c.StateId == stateId && c.IsActive==true, ct)
                          || await _context.ContactAddresses.AnyAsync(a => a.StateId == stateId && a.IsActive==true, ct);

            return isUsed;
        }

        public async Task<IEnumerable<City>> GetCitiesAsync(
         short? stateId,
         string? name,
         string? sortOrder = null, // optional
         CancellationToken ct = default)
        {
            var query = _context.Cities
                .Include(c => c.State!)
                    .ThenInclude(s => s.Country!)
                .Where(c => c.IsActive)
                .AsQueryable();

            if (stateId.HasValue)
                query = query.Where(c => c.StateId == stateId.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(c => c.CityName != null && EF.Functions.ILike(c.CityName, $"%{name}%"));

            // Default to "asc" if null or invalid
            bool descending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
            query = descending
                ? query.OrderByDescending(c => c.CityName)
                : query.OrderBy(c => c.CityName);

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
        public async Task<bool> IsCityInUseAsync(short cityId, CancellationToken ct = default)
        {
            // Check if city is referenced in ContactAddresses
            return await _context.ContactAddresses.AnyAsync(a => a.CityId == cityId && a.IsActive==true, ct);
        }



        public async Task<IEnumerable<Department>> GetDepartmentsAsync(
     short? id,
     string? name,
     string sortOrder = "asc",
     CancellationToken ct = default)
        {
            if (_context.Departments == null)
                throw new InvalidOperationException("Departments DbSet is not initialized.");

            var query = _context.Departments
                                .Where(d => d.IsActive)
                                .AsQueryable();

            if (id.HasValue)
                query = query.Where(d => d.DepartmentId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(d => d.DepartmentName != null &&
                                         EF.Functions.ILike(d.DepartmentName, $"%{name}%"));

            sortOrder = string.IsNullOrWhiteSpace(sortOrder) ? "asc" : sortOrder.ToLower();

            query = sortOrder == "desc"
                ? query.OrderByDescending(d => d.DepartmentName)
                : query.OrderBy(d => d.DepartmentName);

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

        public async Task<bool> IsDepartmentUsedInUsersAsync(short departmentId, CancellationToken ct = default)
        {
            return await _context.Users.AnyAsync(u => u.DepartmentId == departmentId && u.IsActive==true, ct);
        }

        public async Task<IEnumerable<Designation>> GetDesignationsAsync(
    short? id,
    string? name,
    string? sortOrder = null,   // nullable
    CancellationToken ct = default)
        {
            var query = _context.Designations.AsQueryable();

            if (id.HasValue)
                query = query.Where(d => d.DesignationId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(d => d.DesignationName != null &&
                                         d.DesignationName==name);

            // Default to ascending if null or invalid
            bool descending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
            query = descending ? query.OrderByDescending(d => d.DesignationName)
                               : query.OrderBy(d => d.DesignationName);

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

        public async Task<bool> IsDesignationUsedAsync(short designationId, CancellationToken ct = default)
        {
            return await _context.Users.AnyAsync(u => u.DesignationId == designationId && u.IsActive==true, ct);
        }


        public async Task<IEnumerable<Language>> GetLanguagesAsync(
     short? id,
     string? name,
     string? sortOrder = "asc", // nullable, default ascending
     CancellationToken ct = default)
        {
            var query = _context.Set<Language>()
                                .Where(l => l.IsActive)
                                .AsQueryable();

            if (id.HasValue)
                query = query.Where(l => l.LanguageId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(l => l.LanguageName != null &&
                                         EF.Functions.ILike(l.LanguageName, $"%{name}%"));

            // Apply sorting by LanguageName
            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(l => l.LanguageName)
                : query.OrderBy(l => l.LanguageName);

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

        public async Task<bool> IsLanguageReferencedAsync(short languageId, CancellationToken ct = default)
        {
            return await _context.LanguageData
                .AnyAsync(ld => ld.LanguageId == languageId && ld.IsActive==true, ct);
        }


        public async Task<IEnumerable<Team>> GetTeamsAsync(
     short? id,
     string? name,
     short? departmentId,
     string? sortOrder = "asc",   // nullable, default ascending
     CancellationToken ct = default)
        {
            var query = _context.Set<Team>()
                                .Where(t => t.IsActive)
                                .AsQueryable();

            if (id.HasValue)
                query = query.Where(t => t.TeamId == id.Value);

            if (departmentId.HasValue)
                query = query.Where(t => t.DepartmentId == departmentId.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(t => t.TeamName != null && EF.Functions.ILike(t.TeamName, $"%{name}%"));

            // Apply sorting by TeamName
            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(t => t.TeamName)
                : query.OrderBy(t => t.TeamName);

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

        public async Task<bool> IsTeamReferencedAsync(short teamId, CancellationToken ct = default)
        {
            return await _context.Users
                .AnyAsync(u => u.TeamId == teamId && u.IsActive==true, ct);
        }


        public async Task<Shift?> GetShiftByIdAsync(short shiftId, CancellationToken ct = default)
        {
            return await _context.Set<Shift>().FindAsync(new object[] { shiftId }, ct);
        }

        public async Task<Shift> AddShiftAsync(Shift shift, CancellationToken ct = default)
        {
            await _context.Set<Shift>().AddAsync(shift, ct);
            await _context.SaveChangesAsync(ct);
            return shift;
        }
        public async Task<IEnumerable<Shift>> GetShiftsAsync(
     int? shiftId,
     string? Name,
     Guid companyId,
     string? sortOrder = "asc",
     CancellationToken ct = default)
        {
            var query = _context.Shifts
                .Include(s => s.ShiftType)
                .Include(s => s.CreatedByNavigation)
                .Include(s => s.EditedByNavigation)
                .AsQueryable();

            // Filter by company
            query = query.Where(s => s.CompanyId == companyId);

            // **Filter only active records**
            query = query.Where(s => s.IsActive==true); // Only IsActive = true

            if (shiftId.HasValue)
                query = query.Where(s => s.ShiftId == shiftId.Value);

            if (!string.IsNullOrWhiteSpace(Name))
                query = query.Where(s => EF.Functions.ILike(s.ShiftName, $"%{Name.Trim()}%"));

            // Apply sorting
            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(s => s.ShiftName)
                : query.OrderBy(s => s.ShiftName);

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
        public async Task<bool> IsShiftReferencedAsync(short shiftId, CancellationToken ct = default)
        {
            return await _context.AssignShifts
                .AnyAsync(a => a.ShiftId == shiftId && a.IsActive==true, ct);
        }

        public async Task<IEnumerable<AchievementType>> GetAchievementTypesAsync(
     int? id = null,
     string? typeName = null,
     string? sortOrder = "asc",
     CancellationToken ct = default)
        {
            var query = _context.Set<AchievementType>().AsQueryable();

            if (id.HasValue)
                query = query.Where(a => a.AchievementTypeId == id.Value);

            if (!string.IsNullOrWhiteSpace(typeName))
                query = query.Where(a => EF.Functions.ILike(a.TypeName, $"%{typeName}%"));

            query = query.Where(a => a.IsActive);

            // ✅ Apply sorting
            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(a => a.TypeName)
                : query.OrderBy(a => a.TypeName);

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
        public async Task<bool> IsAchievementTypeInUseAsync(int achievementTypeId, CancellationToken ct = default)
        {
            return await _context.EmployeeAchievements
                .AnyAsync(a => a.AchievementTypeId == achievementTypeId && a.IsActive==true, ct);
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

        public async Task<IEnumerable<MenuTransaction>> GetMenuTransactionsAsync(
     long? id = null,
     short? roleId = null,
     Guid? companyId = null,
     bool isSuperAdmin = false,
     CancellationToken ct = default)
        {
            var query = _context.MenuTransactions
                .AsQueryable()
                .Where(mt => mt.IsActive);

            if (id.HasValue)
                query = query.Where(mt => mt.MenuTransactionId == id.Value);

            // 🔹 Super Admin case
            if (isSuperAdmin)
            {
                if (roleId.HasValue)
                    query = query.Where(mt => mt.RoleId == roleId.Value);
                // else: fetch all active transactions (no company filter)
            }
            else
            {
                // 🔹 Non–Super Admin case → restrict by companyId and optionally by roleId
                if (roleId.HasValue)
                    query = query.Where(mt => mt.RoleId == roleId.Value);

                if (companyId.HasValue && companyId != Guid.Empty)
                {
                    query = query.Where(mt =>
                        _context.Roles.Any(r =>
                            r.RoleId == mt.RoleId &&
                            r.IsActive &&
                            r.CompanyId == companyId.Value));
                }
            }

            query = query.OrderBy(mt => mt.MenuTransactionId);

            return await query.ToListAsync(ct);
        }

        public async Task<List<Role>> GetRolesAsync(Guid companyId, CancellationToken ct)
        {
            return await _context.Roles
                .Where(r => r.CompanyId == companyId && r.IsActive)
                .ToListAsync(ct);
        }

        public async Task<List<Menu>> GetMenuTreeByMenuIdAsync(int menuId, CancellationToken ct)
        {
            return await _context.Menus
                .Where(m => m.MenuId == menuId && m.IsActive)
                .Include(m => m.InverseMenuParent.Where(c => c.IsActive))
                .ThenInclude(c => c.InverseMenuParent)
                .ToListAsync(ct);
        }

        public async Task<List<MenuTransaction>> GetMenuTransactionsAsync(
            int roleId,
            Guid companyId,
            CancellationToken ct)
        {
            return await _context.MenuTransactions
                .Where(mt => mt.RoleId == roleId
                          && mt.CompanyId == companyId
                          && mt.IsActive)
                .ToListAsync(ct);
        }

        public async Task<List<Menu>> GetAllActiveMenusWithTreeAsync(CancellationToken ct)
        {
            return await _context.Menus
                .Where(m => m.IsActive && m.MenuParentId == null) // top-level only
                .Include(m => m.InverseMenuParent.Where(c => c.IsActive))
                    .ThenInclude(c => c.InverseMenuParent)
                .ToListAsync(ct);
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
        public async Task<MenuTransaction> AddAsync(MenuTransaction entity, CancellationToken ct = default)
        {
            Console.WriteLine($"[Repo] Adding MenuTransaction: RoleId={entity.RoleId}, MenuId={entity.MenuId}");

            _context.Set<MenuTransaction>().Add(entity);
            var changes = await _context.SaveChangesAsync(ct);

            Console.WriteLine($"[Repo] SaveChanges called. Rows affected: {changes}");
            Console.WriteLine($"[Repo] Generated MenuTransactionId: {entity.MenuTransactionId}");

            return entity; 
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default)
        {
            Console.WriteLine("[Repo] Starting new database transaction...");
            return await _context.Database.BeginTransactionAsync(ct);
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
        public async Task<IEnumerable<MasterMetum>> GetMasterMetaAsync(
      short? id = null,
      string? name = null,
      string? sortOrder = "asc",
      CancellationToken ct = default)
        {
            var query = _context.Set<MasterMetum>().AsQueryable();

            if (id.HasValue)
                query = query.Where(m => m.MasterId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(m => EF.Functions.ILike(m.MasterName, $"%{name}%"));

           
            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(c => c.MasterName)
                : query.OrderBy(c => c.MasterName);

            return await query.ToListAsync(ct);
        }
        public async Task<IEnumerable<ShiftType>> GetShiftTypesAsync(
      int? id,
      string? name,
      string? sortOrder = "asc",  // new optional parameter
      CancellationToken ct = default)
        {
            var query = _context.Set<ShiftType>().Where(s => s.IsActive).AsQueryable();

            if (id.HasValue)
                query = query.Where(s => s.ShiftTypeId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(s => EF.Functions.ILike(s.ShiftTypeName, $"%{name}%"));

            
            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(s => s.CreatedAt)
                : query.OrderBy(s => s.CreatedAt);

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
        public async Task<IEnumerable<Shift>> GetShiftsByShiftTypeIdAsync(int shiftTypeId, CancellationToken ct = default)
        {
            return await _context.Shifts
                .Where(s => s.ShiftTypeId == shiftTypeId && s.IsActive)
                .ToListAsync(ct);
        }

        public async Task<IEnumerable<ApproveCheckListDto>> GetApproveCheckListsAsync(
    short? id,
    int? checkListId,
    string? name,
    Guid companyId,
    CancellationToken ct = default)
        {
            var query = from acl in _context.ApproveCheckLists
                        join cl in _context.CheckLists
                            on acl.CheckListId equals cl.CheckListId
                        where acl.IsActive
                              && cl.IsActive
                              && acl.CompanyId == companyId
                        select new ApproveCheckListDto
                        {
                            ApproveCheckListId = acl.ApproveCheckListId,
                            CheckListId = cl.CheckListId,
                            CheckListName = cl.CheckListName,
                            CompanyId = acl.CompanyId,
                            IsActive = acl.IsActive,
                            CreatedBy = acl.CreatedBy,
                            CreatedAt = acl.CreatedAt,
                            EditedBy = acl.EditedBy,
                            EditedAt = acl.EditedAt
                        };

            if (id.HasValue)
                query = query.Where(x => x.ApproveCheckListId == id.Value);
            if (checkListId.HasValue)
                query = query.Where(x => x.CheckListId == checkListId.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(x => EF.Functions.ILike(x.CheckListName, $"%{name}%"));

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

        public async Task<IEnumerable<CheckList>> GetCheckListAsync(
      short? id,
      string? name,
      string? sortOrder = "asc",
      CancellationToken ct = default)
        {
            var query = _context.CheckLists
                .Where(r => r.IsActive==true)
                .AsQueryable();

            if (id.HasValue)
                query = query.Where(r => r.CheckListId == id.Value);

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(r => r.CheckListName != null &&
                                         r.CheckListName.Contains(name, StringComparison.OrdinalIgnoreCase));


            query = sortOrder?.ToLower() == "desc"
                ? query.OrderByDescending(r => r.CheckListName)
                : query.OrderBy(r => r.CheckListName);

            return await query.ToListAsync(ct);
        }
    }

}

