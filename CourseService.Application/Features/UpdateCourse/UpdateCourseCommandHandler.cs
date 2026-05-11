using CourseService.Application.Interfaces;
using CourseService.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseService.Application.Features.UpdateCourse
{
    public record SkillUpdateDto(string? Id, string Title, string Description, int DisplayOrder);

    public record UpdateCourseCommand(Guid Id, string Title, string Description, int GlobalStatusId, DateTime StartDate, DateTime EndDate, string FinalStageTitle, string FinalStageDescription, List<SkillUpdateDto> Skills) : IRequest<Unit>;

    public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, Unit>
    {
        private readonly ICourseRepository _repository;

        public UpdateCourseCommandHandler(ICourseRepository repository)
        {
            _repository = repository;
        }

        public async Task<Unit> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
        {
            var course = await _repository.GetByIdAsync(request.Id, cancellationToken);

            if (course == null)
                throw new Exception($"Course with ID {request.Id} not found.");

            course.Title = request.Title;
            course.Description = request.Description;
            course.CourseStatusId = request.GlobalStatusId;
            course.StartDate = request.StartDate.ToUniversalTime();
            course.EndDate = request.EndDate.ToUniversalTime();
            course.FinalStageTitle = request.FinalStageTitle;
            course.FinalStageDescription = request.FinalStageDescription;

            course.Skills.Clear();

            foreach (var s in request.Skills)
            {
                course.Skills.Add(new CourseSkill
                {
                    Id = string.IsNullOrEmpty(s.Id) ? Guid.NewGuid() : Guid.Parse(s.Id),
                    CourseId = course.Id,
                    Title = s.Title,
                    Description = s.Description,
                    DisplayOrder = s.DisplayOrder
                });
            }

            await _repository.UpdateAsync(course, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
