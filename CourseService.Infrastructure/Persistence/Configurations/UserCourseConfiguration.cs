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
            builder.ToTable("user_courses");

            builder.HasKey(uc => new { uc.UserId, uc.CourseId });

            builder.Property(uc => uc.UserId).HasColumnName("user_id");
            builder.Property(uc => uc.CourseId).HasColumnName("course_id");

            builder.HasOne(uc => uc.Course)
                .WithMany(c => c.UserCourses)
                .HasForeignKey(uc => uc.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(uc => uc.EnrolledAt)
                .HasColumnName("enrolled_at")
                .IsRequired()
                .HasDefaultValueSql("CURRENT_TIMESTAMP");
        }
    }
}
