using CourseService.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseService.Application.Features.RemoveMentor
{
    public record RemoveMentorCommand(Guid CourseId, Guid UserId) : IRequest;

    public class RemoveMentorCommandHandler : IRequestHandler<RemoveMentorCommand>
    {
        private readonly ICourseRepository _repository;

        public RemoveMentorCommandHandler(ICourseRepository repository)
        {
            _repository = repository;
        }

        public async Task Handle(RemoveMentorCommand request, CancellationToken cancellationToken)
        {
            var existingRecord = await _repository.GetUserCourseAsync(request.CourseId, request.UserId, cancellationToken);

            if (existingRecord == null)
            {
                return;
            }

            await _repository.RemoveUserCourseAsync(existingRecord, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);
        }
    }
}
