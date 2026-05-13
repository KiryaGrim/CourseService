using CourseService.Application.Interfaces;
using CourseService.Domain.Entities;
using Grpc.Core;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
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
                throw new RpcException(new Status(StatusCode.NotFound, $"Курс с ID {request.Id} не найден в БД"));

            course.Title = request.Title;
            course.Description = request.Description;
            course.CourseStatusId = request.GlobalStatusId;
            course.StartDate = DateTime.SpecifyKind(request.StartDate, DateTimeKind.Utc);
            course.EndDate = DateTime.SpecifyKind(request.EndDate, DateTimeKind.Utc);
            course.FinalStageTitle = request.FinalStageTitle;
            course.FinalStageDescription = request.FinalStageDescription;

            course.Skills.Clear();

            foreach (var s in request.Skills)
            {
                var newSkill = new CourseSkill
                {
                    Id = Guid.NewGuid(),
                    CourseId = course.Id,
                    Title = s.Title,
                    Description = s.Description,
                    DisplayOrder = s.DisplayOrder
                };

                _repository.MarkAsAdded(newSkill);

                course.Skills.Add(newSkill);
            }

            try
            {
                await _repository.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new RpcException(new Status(StatusCode.Aborted, "Конфликт параллельного доступа. Данные не были изменены."));
            }

            return Unit.Value;
        }
    }
}
