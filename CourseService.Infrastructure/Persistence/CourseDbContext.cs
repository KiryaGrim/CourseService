using CourseService.Domain.Entities;
using CourseService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseService.Infrastructure.Persistence
{
    public class CourseDbContext : DbContext, IUnitOfWork
    {
        public CourseDbContext(DbContextOptions<CourseDbContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
        }

        public DbSet<Course> Courses => Set<Course>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CourseDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
