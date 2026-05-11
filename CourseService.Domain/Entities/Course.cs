using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseService.Domain.Entities
{
    public class Course
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? ImageUrl { get; set; }
        public string? FinalStageTitle { get; set; }
        public string? FinalStageDescription { get; set; }
        public int CourseStatusId { get; set; }
        public DateTime CreatedAt { get; set; }

        public List<UserCourses> UserCourses { get; set; } = new();
        public List<CourseSkill> Skills { get; set; } = new();
    }
}
