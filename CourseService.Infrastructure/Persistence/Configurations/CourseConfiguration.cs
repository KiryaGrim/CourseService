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
            builder.ToTable("Courses");

            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id)
                .HasColumnName("Id");

            builder.Property(c => c.Title)
                .HasColumnName("Title")
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(c => c.Description)
                .HasColumnName("Description");

            builder.Property(c => c.StartDate)
                .HasColumnName("StartDate")
                .HasColumnType("date")
                .IsRequired();

            builder.Property(c => c.EndDate)
                .HasColumnName("EndDate")
                .HasColumnType("date")
                .IsRequired();

            builder.Property(c => c.ImageUrl)
                .HasColumnName("ImageUrl")
                .HasMaxLength(500);

            builder.Property(c => c.FinalStageTitle)
                .HasColumnName("FinalStageTitle")
                .HasMaxLength(255);

            builder.Property(c => c.FinalStageDescription)
                .HasColumnName("FinalStageDescription");

            builder.Property(c => c.CourseStatusId)
                .HasColumnName("CourseStatusId")
                .IsRequired();

            builder.Property(c => c.CreatedAt)
                .HasColumnName("CreatedAt")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.HasOne<CourseStatus>()
                .WithMany()
                .HasForeignKey(c => c.CourseStatusId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_Courses_CourseStatuses");

            builder.HasMany(c => c.Skills)
                .WithOne()
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Navigation(c => c.Skills).AutoInclude();
        }
    }
}
