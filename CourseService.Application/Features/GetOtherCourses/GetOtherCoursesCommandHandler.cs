using CourseService.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseService.Application.Features.GetOtherCourses
{
    public record CourseDto(Guid Id, string Title, int Status, DateTime StartDate, DateTime EndDate);

    public record GetOtherCoursesCommand(Guid UserId) : IRequest<List<CourseDto>>;

    internal sealed class GetOtherCoursesQueryHandler(ICourseRepository courseRepository) : IRequestHandler<GetOtherCoursesCommand, List<CourseDto>>
    {
        public async Task<List<CourseDto>> Handle(GetOtherCoursesCommand request, CancellationToken ct)
        {
            var courses = await courseRepository.GetOtherCoursesByUserIdAsync(request.UserId, ct);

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
