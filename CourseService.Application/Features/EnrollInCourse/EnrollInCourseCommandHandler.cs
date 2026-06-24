using CourseService.Application.Interfaces;
using CourseService.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseService.Application.Features.EnrollInCourse
{
    public record EnrollInCourseCommand(Guid CourseId, Guid UserId) : IRequest;

    public class EnrollInCourseCommandHandler : IRequestHandler<EnrollInCourseCommand>
    {
        private readonly ICourseRepository _repository;

        public EnrollInCourseCommandHandler(ICourseRepository repository)
        {
            _repository = repository;
        }

        public async Task Handle(EnrollInCourseCommand request, CancellationToken cancellationToken)
        {
            var existingRecord = await _repository.GetUserCourseAsync(request.CourseId, request.UserId, cancellationToken);

            if (existingRecord != null)
            {
                return; // Пользователь уже записан на курс
            }

            var enrollment = new UserCourses
            {
                CourseId = request.CourseId,
                UserId = request.UserId,
                EnrolledAt = DateTime.UtcNow
            };

            await _repository.AddUserCourseAsync(enrollment, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);
        }
    }
}
