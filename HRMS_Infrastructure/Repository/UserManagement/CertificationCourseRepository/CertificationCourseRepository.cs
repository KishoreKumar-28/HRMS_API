using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.CertificationCourse;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.UserManagement.CertificationCourse;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserManagement.CertificationCourseRepository
{
    public class CertificationCourseRepository : ICertificationCourseRepository
    {
        private readonly HRMSDbContext _context;

        public CertificationCourseRepository(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task AddCertificationCourse(CertificationCourse course, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            var status = await _context.Statuses.FirstOrDefaultAsync(x => x.StatusAction == "Pending", cancellationToken);
            if (status == null)
            {
                throw new Exception("Active status not found in the database.");
            }

            course.StatusId = status.StatusId;

            _context.CertificationCourses.Add(course);
            await _context.SaveChangesAsync(cancellationToken);


            await transaction.CommitAsync(cancellationToken);
        }

        public async Task UpdateCertificationCourse(CertificationCourse course, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            if (course.UserId != userId)
            {
                throw new UnauthorizedAccessException("You can only update your own certification courses.");
            }

            var status = await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == "Pending" && s.IsActive == true, cancellationToken);

            course.StatusId = status.StatusId;

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<CertificationCourse> GetCertificationCourseById(int courseId)
        {
            return await _context.CertificationCourses.Where(c => c.CourseId == courseId && c.IsActive == true).FirstOrDefaultAsync();
        }

        public async Task<Status?> GetStatusById(int statusId, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusId == statusId, cancellationToken);
        }

        public async Task<bool> IsActiveUserExists(int userId, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .AnyAsync(u => u.UserId == userId && u.IsActive == true, cancellationToken);
        }

        public async Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken)
        {
            return await _context.Statuses.FirstOrDefaultAsync(s => s.StatusAction == action, cancellationToken);
        }

        public async Task<(IEnumerable<CertificationCourse> Courses, int TotalCount)> GetCertificationCourses(
    int userId,
    int? courseId = null,
    int pageNo = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default)
        {
            var query = _context.CertificationCourses
                .Include(c => c.CreatedByNavigation)  
                .Include(c => c.EditedByNavigation)   
                .Include(c => c.User)                 
                .Include(c => c.StatusNavigation)               
                .Where(c => c.IsActive == true && c.UserId == userId);

            if (courseId.HasValue && courseId.Value > 0)
            {
                query = query.Where(c => c.CourseId == courseId.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var courses = await query
                .OrderBy(c => c.CourseId)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (courses, totalCount);
        }

        public async Task DeleteCertificationCourse(CertificationCourse course, int userId, CancellationToken cancellationToken = default)
        {
            if (course == null)
            {
                throw new ArgumentNullException(nameof(course));
            }
            if (userId <= 0)
            {
                throw new ArgumentNullException(nameof(userId));
            }
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            _context.CertificationCourses.Update(course);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        // HR use
        public async Task UpdateCertificationCourseStatus(int courseId, int statusId, int userId, CancellationToken cancellationToken = default)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        // HR use
        public async Task<IEnumerable<CertificationCourse>> GetCertificationCoursesByStatus(int? courseId, int statusId, int userId, int? targetUserId, CancellationToken cancellationToken = default)
        {
            var status = await _context.Statuses
                .FirstOrDefaultAsync(s => s.StatusId == statusId && s.IsActive == true, cancellationToken);

            if (status == null)
            {
                throw new ArgumentException($"Invalid StatusId: {statusId}. Allowed values must exist in Statuses table.");
            }


            IQueryable<CertificationCourse> query = _context.CertificationCourses
                .Where(c => c.IsActive == true && c.StatusId == statusId);

            if (courseId.HasValue && courseId.Value > 0)
            {
                query = query.Where(c => c.CourseId == courseId.Value);
            }


            if (targetUserId.HasValue && targetUserId.Value > 0)
            {
                query = query.Where(c => c.CreatedBy == targetUserId.Value);
            }

            return await query.ToListAsync(cancellationToken);


        }

        public IQueryable<CertificationCourse> GetCertificationCoursesByStatusQueryable(
    int? courseId,
    int? statusId,
    int userId,
    int? targetUserId)
        {
           
            var query = _context.CertificationCourses
                .AsNoTracking()
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.EditedByNavigation)
                .Include(c => c.User)
                .Include(c => c.StatusNavigation)
                .Where(c => c.IsActive == true);

            if (statusId.HasValue && statusId.Value > 0)
                query = query.Where(c => c.StatusId == statusId.Value);

            if (courseId.HasValue && courseId.Value > 0)
                query = query.Where(c => c.CourseId == courseId.Value);
            
            if (targetUserId.HasValue && targetUserId.Value > 0)
                query = query.Where(c => c.CreatedBy == targetUserId.Value);

            return query;
        }     

    }
}
