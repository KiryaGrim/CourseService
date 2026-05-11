using CourseService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseService.Infrastructure.Persistence.Configurations
{
    public class UserCoursesConfiguration : IEntityTypeConfiguration<UserCourses>
    {
        public void Configure(EntityTypeBuilder<UserCourses> builder)
        {
            builder.ToTable("UserCourses");

            builder.HasKey(uc => new { uc.UserId, uc.CourseId });

            builder.HasOne(uc => uc.Course)
                .WithMany(c => c.UserCourses)
                .HasForeignKey(uc => uc.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(uc => uc.EnrolledAt)
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        }
    }
}
