using CourseService.Application.Features.GetMyCourses;
using CourseService.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseService.Application.Features.GetCourse
{
    public record SkillDto(Guid Id, string Title, string Description, int DisplayOrder);
    public record CourseDto(Guid Id, string Title, string Description, int Status, DateTime StartDate, DateTime EndDate, string FinalStageTitle, string FinalStageDescription, List<SkillDto> Skills);

    public record GetCourseCommand(Guid CourseId) : IRequest<CourseDto>;

    internal sealed class GetCourseCommandHandler(ICourseRepository courseRepository)
    : IRequestHandler<GetCourseCommand, CourseDto>
    {
        public async Task<CourseDto> Handle(GetCourseCommand request, CancellationToken ct)
        {
            var course = await courseRepository.GetByIdAsync(request.CourseId, ct);

            if (course == null) return null;

            var skillsDto = course.Skills.Select(s => new SkillDto(
                s.Id,
                s.Title,
                s.Description,
                s.DisplayOrder
            )).ToList();

            return new CourseDto(
                course.Id,
                course.Title,
                course.Description,
                (int)course.CourseStatusId,
                course.StartDate,
                course.EndDate,
                course.FinalStageTitle,
                course.FinalStageDescription,
                skillsDto
            );
        }
    }
}
