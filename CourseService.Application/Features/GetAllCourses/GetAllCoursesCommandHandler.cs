using CourseService.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseService.Application.Features.GetCourses
{
    public record CourseDto(Guid Id, string Title, int Status, DateTime StartDate, DateTime EndDate);

    public record GetAllCoursesCommand() : IRequest<List<CourseDto>>;

    internal sealed class GetMyCoursesQueryHandler(ICourseRepository courseRepository)
        : IRequestHandler<GetAllCoursesCommand, List<CourseDto>>
    {
        public async Task<List<CourseDto>> Handle(GetAllCoursesCommand request, CancellationToken ct)
        {
            var courses = await courseRepository.GetAllCoursesAsync(ct);

            return courses.Select(c => new CourseDto(
                c.Id,
                c.Title,
                (int)c.CourseStatusId,
                c.StartDate,
                c.EndDate
            )).ToList();
        }
    }
}
