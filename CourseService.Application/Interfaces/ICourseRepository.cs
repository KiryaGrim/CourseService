using CourseService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseService.Application.Interfaces
{
    public interface ICourseRepository
    {
        Task<Course> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task AddAsync(Course course, CancellationToken cancellationToken);
        Task UpdateAsync(Course course, CancellationToken cancellationToken);
        Task DeleteAsync(Course course, CancellationToken cancellationToken);
        Task SaveChangesAsync(CancellationToken cancellationToken);
        Task<List<Course>> GetMyCoursesByUserIdAsync(Guid userId, CancellationToken cancellationToken);
        Task<List<Course>> GetOtherCoursesByUserIdAsync(Guid userId, CancellationToken ct);
        Task<List<Course>> GetAllCoursesAsync(CancellationToken ct);
        void MarkAsAdded<TEntity>(TEntity entity) where TEntity : class;
        Task<UserCourses?> GetUserCourseAsync(Guid courseId, Guid userId, CancellationToken cancellationToken);
        Task AddUserCourseAsync(UserCourses userCourse, CancellationToken cancellationToken);
        Task RemoveUserCourseAsync(UserCourses userCourse, CancellationToken cancellationToken);
    }
}
