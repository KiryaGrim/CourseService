using CourseService.Application.Interfaces;
using CourseService.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseService.Application.Features.CreateCourse
{
    public record SkillCreateDto(string Title, string Description, int DisplayOrder);

    public record CreateCourseCommand(string Title, string Description, DateTime StartDate, DateTime EndDate, string FinalStageTitle, string FinalStageDescription, List<SkillCreateDto> Skills) : IRequest<Guid>;

    public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, Guid>
    {
        private readonly ICourseRepository _repository;

        public CreateCourseCommandHandler(ICourseRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
        {
            var course = new Course
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                CourseStatusId = 1,
                FinalStageTitle = request.FinalStageTitle,
                FinalStageDescription = request.FinalStageDescription,
                Skills = request.Skills.Select(s => new CourseSkill
                {
                    Id = Guid.NewGuid(),
                    Title = s.Title,
                    Description = s.Description,
                    DisplayOrder = s.DisplayOrder
                }).ToList()
            };

            await _repository.AddAsync(course, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return course.Id;
        }
    }
}
