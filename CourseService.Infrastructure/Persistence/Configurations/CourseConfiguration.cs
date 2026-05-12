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
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.ToTable("courses");

            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).HasColumnName("id");

            builder.Property(c => c.Title)
                .HasColumnName("title")
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(c => c.Description)
                .HasColumnName("description");

            builder.Property(c => c.StartDate)
                .HasColumnName("start_date")
                .HasColumnType("date")
                .IsRequired();

            builder.Property(c => c.EndDate)
                .HasColumnName("end_date")
                .HasColumnType("date")
                .IsRequired();

            builder.Property(c => c.ImageUrl)
                .HasColumnName("image_url")
                .HasMaxLength(500);

            builder.Property(c => c.FinalStageTitle)
                .HasColumnName("final_stage_title")
                .HasMaxLength(255);

            builder.Property(c => c.FinalStageDescription)
                .HasColumnName("final_stage_description");

            builder.Property(c => c.CourseStatusId)
                .HasColumnName("course_status_id")
                .IsRequired();

            builder.Property(c => c.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.HasOne<CourseStatus>()
                .WithMany()
                .HasForeignKey(c => c.CourseStatusId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(c => c.Skills)
                .WithOne()
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(c => c.Skills).AutoInclude();
        }
    }
}
