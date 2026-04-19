using Application.Abstractions.Repositories.Sessions;
using Application.Abstractions.Services.Sessions;
using Application.Common.Results;
using Application.Dtos.Sessions;
using Domain.Entities;
using Domain.Exceptions;

namespace Infrastructure.Services;

public class SessionsService(ISessionRepository sessionRepository) : ISessionsService
{
    public async Task<Result> CreateSessionAsync(CreateSessionDto dto)
    {
        try
        {
            var session = new Session(
                dto.Title,
                dto.Description,
                dto.Instructor,
                dto.Category,
                dto.Date,
                dto.StartTime,
                dto.EndTime,
                dto.MaxCapacity
            );

            await sessionRepository.AddAsync(session);
            await sessionRepository.SaveChangesAsync();

            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(new Error("Session.Invalid", ex.Message));
        }
    }

    public async Task<IEnumerable<SessionDto>> GetAllAsync()
    {
        var sessions = await sessionRepository.GetAllAsync();

        return sessions.Select(session => new SessionDto
        {
            Id = session.Id,
            Title = session.Title,
            Description = session.Description,
            Instructor = session.Instructor,
            Category = session.Category,
            Date = session.Date,
            StartTime = session.StartTime,
            EndTime = session.EndTime,
            MaxCapacity = session.MaxCapacity
        });
    }

    public async Task<Result> DeleteSessionAsync(int id)
    {
        var session = await sessionRepository.GetByIdAsync(id);
        if (session is null)
            return Result.Failure(new Error("Session.NotFound", "Session not found."));

        sessionRepository.Remove(session);
        await sessionRepository.SaveChangesAsync();

        return Result.Success();
    }
}
