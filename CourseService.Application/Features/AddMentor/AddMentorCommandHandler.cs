using CourseService.Application.Interfaces;
using CourseService.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseService.Application.Features.AddMentor
{
    public record AddMentorCommand(Guid CourseId, Guid UserId) : IRequest;

    public class AddMentorCommandHandler : IRequestHandler<AddMentorCommand>
    {
        private readonly ICourseRepository _repository;

        public AddMentorCommandHandler(ICourseRepository repository)
        {
            _repository = repository;
        }

        public async Task Handle(AddMentorCommand request, CancellationToken cancellationToken)
        {
            var existingRecord = await _repository.GetUserCourseAsync(request.CourseId, request.UserId, cancellationToken);

            if (existingRecord != null)
            {
                return;
            }

            var mentorRelation = new UserCourses
            {
                CourseId = request.CourseId,
                UserId = request.UserId,
                EnrolledAt = DateTime.UtcNow
            };

            await _repository.AddUserCourseAsync(mentorRelation, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);
        }
    }
}
