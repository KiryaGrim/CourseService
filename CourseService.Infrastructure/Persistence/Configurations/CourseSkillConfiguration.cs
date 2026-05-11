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
    public class CourseSkillConfiguration : IEntityTypeConfiguration<CourseSkill>
    {
        public void Configure(EntityTypeBuilder<CourseSkill> builder)
        {
            builder.ToTable("CourseSkills");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Title)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(s => s.Description)
                .IsRequired();

            builder.Property(s => s.DisplayOrder)
                .HasColumnName("DisplayOrder")
                .HasDefaultValue(0);

            builder.Property(s => s.CourseId)
                .HasColumnName("CourseId")
                .IsRequired();
        }
    }
}
