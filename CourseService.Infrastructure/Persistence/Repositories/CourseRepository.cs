using CourseService.Application.Interfaces;
using CourseService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace CourseService.Infrastructure.Persistence.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly CourseDbContext _context;

        public CourseRepository(CourseDbContext context)
        {
            _context = context;
        }

        public async Task<Course?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Courses
                .Include(c => c.Skills)
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public async Task AddAsync(Course course, CancellationToken cancellationToken)
        {
            await _context.Courses.AddAsync(course, cancellationToken);
        }

        public async Task UpdateAsync(Course course, CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Course course, CancellationToken cancellationToken)
        {
            _context.Courses.Remove(course);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<Course>> GetMyCoursesByUserIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _context.Courses
                .AsNoTracking()
                .Where(c => c.UserCourses.Any(uc => uc.UserId == userId))
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Course>> GetOtherCoursesByUserIdAsync(Guid userId, CancellationToken ct)
        {
            return await _context.Courses
                .AsNoTracking()
                .Where(c => !c.UserCourses.Any(uc => uc.UserId == userId)) 
                .ToListAsync(ct);
        }

        public async Task<List<Course>> GetAllCoursesAsync(CancellationToken ct)
        {
            return await _context.Courses
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public void MarkAsAdded<TEntity>(TEntity entity) where TEntity : class
        {
            _context.Entry(entity).State = Microsoft.EntityFrameworkCore.EntityState.Added;
        }

        public async Task<UserCourses?> GetUserCourseAsync(Guid courseId, Guid userId, CancellationToken cancellationToken)
        {
            return await _context.Set<UserCourses>()
                .FirstOrDefaultAsync(uc => uc.CourseId == courseId && uc.UserId == userId, cancellationToken);
        }

        public async Task AddUserCourseAsync(UserCourses userCourse, CancellationToken cancellationToken)
        {
            await _context.Set<UserCourses>().AddAsync(userCourse, cancellationToken);
        }

        public Task RemoveUserCourseAsync(UserCourses userCourse, CancellationToken cancellationToken)
        {
            _context.Set<UserCourses>().Remove(userCourse);
            return Task.CompletedTask;
        }

        public async Task<List<Guid>> GetUserIdsByCourseIdAsync(Guid courseId, CancellationToken cancellationToken)
        {
            return await _context.Set<UserCourses>()
                .Where(uc => uc.CourseId == courseId)
                .Select(uc => uc.UserId)
                .ToListAsync(cancellationToken);
        }
    }
}
