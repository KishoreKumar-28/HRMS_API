using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public class EmployeeOtherCourseRepo : IEmployeeOtherCourseData
    {
        private readonly HRMSDbContext _hRMSDbContext;

        public EmployeeOtherCourseRepo(HRMSDbContext hRMSDbContext)
        {
            _hRMSDbContext = hRMSDbContext;
        }

        public async Task<IEnumerable<EmployeeOtherCourse>> GetEmployeeOtherCoursesAsync(
         int? userId = null,
         bool? isActive = null,
         CancellationToken ct = default)
        {
            var query = _hRMSDbContext.EmployeeOtherCourses.AsQueryable();

            if (userId.HasValue)
                query = query.Where(c => c.UserId == userId);

            if (isActive.HasValue)
                query = query.Where(c => c.IsActive == isActive);

            return await query.ToListAsync(ct);
        }

        public async Task<EmployeeOtherCourse?> GetByIdAsync(int courseId, CancellationToken ct = default)
        {
            return await _hRMSDbContext.EmployeeOtherCourses
                .FirstOrDefaultAsync(c => c.CourseId == courseId, ct);
        }

        public async Task<EmployeeOtherCourse> AddAsync(EmployeeOtherCourse entity, CancellationToken ct = default)
        {
            _hRMSDbContext.EmployeeOtherCourses.Add(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
            return entity;
        }

        public async Task UpdateAsync(EmployeeOtherCourse entity, CancellationToken ct = default)
        {
            _hRMSDbContext.EmployeeOtherCourses.Update(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(EmployeeOtherCourse entity, CancellationToken ct = default)
        {
            _hRMSDbContext.EmployeeOtherCourses.Remove(entity);
            await _hRMSDbContext.SaveChangesAsync(ct);
        }
    }
}
