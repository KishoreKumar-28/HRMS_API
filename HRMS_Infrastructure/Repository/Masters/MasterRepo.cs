using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Masters;
using Microsoft.EntityFrameworkCore;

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

           
            var reason = new Reason
            {
                TableName = nameof(Role),
                RecordId = role.RoleId,
                ColumnName = "All",
                OldValue = null,
                NewValue = $"RoleName={role.RoleName}, IsActive={role.IsActive}",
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
            if (role == null)
                return false;

            var oldName = role.RoleName;
            role.RoleName = roleName;
            role.EditedBy = 1; 
            role.EditedAt = DateTime.UtcNow;
            var reason = new Reason
            {
                TableName = nameof(Role),
                RecordId = role.RoleId,
                ColumnName = nameof(Role.RoleName),
                OldValue = oldName,
                NewValue = roleName,
                ReasonText = "Role Updated",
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




        public async Task<bool> DeleteRoleAsync(short id)
        {
            var role = await _context.Set<Role>().FindAsync(id);
            if (role == null)
                return false;

           
            role.IsActive = false;
            role.EditedAt = DateTime.UtcNow;
            role.EditedBy = 1; 

           
            _context.Set<Reason>().Add(new Reason
            {
                TableName = nameof(Role),
                RecordId = id,
                ColumnName = "All",
                OldValue = $"RoleName={role.RoleName}, IsActive={true}",
                NewValue = $"IsActive={false}",
                ReasonText = "Deleted Successfully",
                EditBy = 1,
                EditedAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
            return true;
        }

    }
}
