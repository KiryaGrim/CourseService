using CourseService.Application.Interfaces;
using CourseService.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseService.Application.Features.GetMyCourses
{
    public record CourseDto(Guid Id, string Title, int Status, DateTime StartDate, DateTime EndDate);

    public record GetMyCoursesCommand(Guid UserId) : IRequest<List<CourseDto>>;

    internal sealed class GetMyCoursesQueryHandler(ICourseRepository courseRepository) : IRequestHandler<GetMyCoursesCommand, List<CourseDto>>
    {
        public async Task<List<CourseDto>> Handle(GetMyCoursesCommand request, CancellationToken ct)
        {
            var courses = await courseRepository.GetMyCoursesByUserIdAsync(request.UserId, ct);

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
