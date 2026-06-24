using CourseService.Application.Features.AddMentor;
using CourseService.Application.Features.CancelEnrollment;
using CourseService.Application.Features.CreateCourse;
using CourseService.Application.Features.DeleteCourse;
using CourseService.Application.Features.EnrollInCourse;
using CourseService.Application.Features.GetCourse;
using CourseService.Application.Features.GetCourses;
using CourseService.Application.Features.GetCourseUsers;
using CourseService.Application.Features.GetMyCourses;
using CourseService.Application.Features.GetOtherCourses;
using CourseService.Application.Features.RemoveMentor;
using CourseService.Application.Features.UpdateCourse;
using CourseService.Domain.Entities;
using CourseService.Presentation.Protos;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Course = CourseService.Presentation.Protos.Course;
using CourseStatus = CourseService.Presentation.Protos.CourseStatus;

namespace CourseService.Presentation.Services;

public class CourseGrpcService : Course.CourseBase
{
    private readonly IMediator _mediator;

    public CourseGrpcService(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize(Roles = "Admin")]
    public override async Task<GetCourseUsersResponse> GetCourseUsers(GetCourseUsersRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.CourseId, out var courseId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Некорректный формат ID курса"));
        }

        var userIds = await _mediator.Send(new GetCourseUsersCommand(courseId), context.CancellationToken);

        var response = new GetCourseUsersResponse();

        response.UserIds.AddRange(userIds.Select(id => id.ToString()));

        return response;
    }

    [Authorize]
    public override async Task<Empty> EnrollInCourse(EnrollInCourseRequest request, ServerCallContext context)
    {
        var userIdClaim = context.GetHttpContext().User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            throw new RpcException(new Status(StatusCode.Unauthenticated, "UserId не найден в токене"));
        }

        var userId = Guid.Parse(userIdClaim.Value);

        if (!Guid.TryParse(request.CourseId, out var courseId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Некорректный формат CourseId"));
        }

        await _mediator.Send(new EnrollInCourseCommand(courseId, userId), context.CancellationToken);

        return new Empty();
    }

    [Authorize]
    public override async Task<Empty> CancelEnrollment(CancelEnrollmentRequest request, ServerCallContext context)
    {
        var userIdClaim = context.GetHttpContext().User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            throw new RpcException(new Status(StatusCode.Unauthenticated, "UserId не найден в токене"));
        }

        var userId = Guid.Parse(userIdClaim.Value);

        if (!Guid.TryParse(request.CourseId, out var courseId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Некорректный формат CourseId"));
        }

        await _mediator.Send(new CancelEnrollmentCommand(courseId, userId), context.CancellationToken);

        return new Empty();
    }

    [Authorize(Roles = "Admin")]
    public override async Task<Empty> AddMentor(AddMentorRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.CourseId, out var courseId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Некорректный формат CourseId"));
        }

        if (!Guid.TryParse(request.UserId, out var mentorId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Некорректный формат UserId"));
        }

        await _mediator.Send(new AddMentorCommand(courseId, mentorId), context.CancellationToken);

        return new Empty();
    }

    [Authorize(Roles = "Admin")]
    public override async Task<Empty> RemoveMentor(RemoveMentorRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.CourseId, out var courseId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Некорректный формат CourseId"));
        }

        if (!Guid.TryParse(request.UserId, out var mentorId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Некорректный формат UserId"));
        }

        await _mediator.Send(new RemoveMentorCommand(courseId, mentorId), context.CancellationToken);

        return new Empty();
    }

    [Authorize(Roles = "Admin")]
    public override async Task<CourseResponse> CreateCourse(CreateCourseRequest request, ServerCallContext context)
    {
        var skillsForCommand = request.Skills.Select(s => new SkillCreateDto(s.Title, s.Description, s.DisplayOrder)).ToList();

        var command = new CreateCourseCommand(
            request.Title,
            request.Description,
            request.StartDate.ToDateTime(),
            request.EndDate.ToDateTime(),
            request.FinalStageTitle,
            request.FinalStageDescription,
            skillsForCommand
        );

        var courseId = await _mediator.Send(command, context.CancellationToken);

        var response = new CourseResponse
        {
            Course = new CourseItem
            {
                Id = courseId.ToString(),
                Title = request.Title,
                Description = request.Description,
                GlobalStatus = CourseStatus.NotStarted,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                FinalStageTitle = request.FinalStageTitle,
                FinalStageDescription = request.FinalStageDescription
            }
        };

        response.Course.Skills.AddRange(request.Skills.Select(s => new CourseSkillItem
        {
            Title = s.Title,
            Description = s.Description,
            DisplayOrder = s.DisplayOrder
        }));

        return response;
    }

    [Authorize(Roles = "Admin")]
    public override async Task<CourseResponse> UpdateCourse(UpdateCourseRequest request, ServerCallContext context)
    {
        var skillsForCommand = request.Skills.Select(s => new SkillUpdateDto(
            s.Id,
            s.Title,
            s.Description,
            s.DisplayOrder)).ToList();

        var command = new UpdateCourseCommand(
            Guid.Parse(request.Id),
            request.Title,
            request.Description,
            (int)request.GlobalStatus,
            request.StartDate.ToDateTime(),
            request.EndDate.ToDateTime(),
            request.FinalStageTitle,
            request.FinalStageDescription,
            skillsForCommand
        );

        await _mediator.Send(command, context.CancellationToken);

        var response = new CourseResponse
        {
            Course = new CourseItem
            {
                Id = request.Id,
                Title = request.Title,
                Description = request.Description,
                GlobalStatus = request.GlobalStatus,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                ImageUrl = request.ImageUrl,
                FinalStageTitle = request.FinalStageTitle,
                FinalStageDescription = request.FinalStageDescription
            }
        };

        response.Course.Skills.AddRange(request.Skills);

        return response;
    }

    [Authorize(Roles = "Admin")]
    public override async Task<Empty> DeleteCourse(DeleteCourseRequest request, ServerCallContext context)
    {
        var command = new DeleteCourseCommand(Guid.Parse(request.Id));

        await _mediator.Send(command, context.CancellationToken);

        return new Empty();
    }

    [Authorize]
    public override async Task<GetMyCoursesResponse> GetMyCourses(GetMyCoursesRequest request, ServerCallContext context)
    {
        var userIdClaim = context.GetHttpContext().User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            throw new RpcException(new Status(StatusCode.Unauthenticated, "UserId не найден в токене"));
        }

        var userId = Guid.Parse(userIdClaim.Value);

        var courses = await _mediator.Send(new GetMyCoursesCommand(userId), context.CancellationToken);

        var response = new GetMyCoursesResponse();
        response.Courses.AddRange(courses.Select(c => new CourseItem
        {
            Id = c.Id.ToString(),
            Title = c.Title,
            GlobalStatus = (CourseStatus)c.Status,
            StartDate = Timestamp.FromDateTime(DateTime.SpecifyKind(c.StartDate, DateTimeKind.Utc)),
            EndDate = Timestamp.FromDateTime(DateTime.SpecifyKind(c.EndDate, DateTimeKind.Utc))
        }));

        return response;
    }

    [Authorize]
    public override async Task<GetOtherCoursesResponse> GetOtherCourses(GetOtherCoursesRequest request, ServerCallContext context)
    {
        var userIdClaim = context.GetHttpContext().User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
        {
            throw new RpcException(new Status(StatusCode.Unauthenticated, "UserId не найден в токене"));
        }

        var userId = Guid.Parse(userIdClaim.Value);

        var courses = await _mediator.Send(new GetOtherCoursesCommand(userId), context.CancellationToken);

        var response = new GetOtherCoursesResponse();
        response.Courses.AddRange(courses.Select(c => new CourseItem
        {
            Id = c.Id.ToString(),
            Title = c.Title,
            GlobalStatus = (CourseStatus)c.Status,
            StartDate = Timestamp.FromDateTime(DateTime.SpecifyKind(c.StartDate, DateTimeKind.Utc)),
            EndDate = Timestamp.FromDateTime(DateTime.SpecifyKind(c.EndDate, DateTimeKind.Utc))
        }));

        return response;
    }

    [Authorize]
    public override async Task<CourseResponse> GetCourse(GetCourseRequest request, ServerCallContext context)
    {
        if (!Guid.TryParse(request.Id, out var courseId))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Некорректный формат CourseId"));
        }

        var course = await _mediator.Send(new GetCourseCommand(courseId), context.CancellationToken);

        if (course == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Курс с ID {courseId} не найден"));
        }

        var response = new CourseResponse
        {
            Course = new CourseItem
            {
                Id = courseId.ToString(),
                Title = course.Title,
                Description = course.Description,
                GlobalStatus = (CourseStatus)course.Status,
                StartDate = Timestamp.FromDateTime(DateTime.SpecifyKind(course.StartDate, DateTimeKind.Utc)),
                EndDate = Timestamp.FromDateTime(DateTime.SpecifyKind(course.EndDate, DateTimeKind.Utc)),
                FinalStageTitle = course.FinalStageTitle,
                FinalStageDescription = course.FinalStageDescription
            }
        };

        if (course.Skills != null && course.Skills.Any())
        {
            var skillItems = course.Skills.Select(s => new CourseSkillItem
            {
                Id = s.Id.ToString(),
                Title = s.Title,
                Description = s.Description,
                DisplayOrder = s.DisplayOrder
            });

            response.Course.Skills.AddRange(skillItems);
        }

        return response;
    }

    [Authorize(Roles = "Admin")]
    public override async Task<GetAllCoursesResponse> GetAllCourses(GetAllCoursesRequest request, ServerCallContext context)
    {
        var courses = await _mediator.Send(new GetAllCoursesCommand(), context.CancellationToken);

        var response = new GetAllCoursesResponse();

        response.Courses.AddRange(courses.Select(c => new CourseItem
        {
            Id = c.Id.ToString(),
            Title = c.Title,
            GlobalStatus = (CourseStatus)c.Status,
            StartDate = Timestamp.FromDateTime(DateTime.SpecifyKind(c.StartDate, DateTimeKind.Utc)),
            EndDate = Timestamp.FromDateTime(DateTime.SpecifyKind(c.EndDate, DateTimeKind.Utc))
        }));

        return response;
    }
}