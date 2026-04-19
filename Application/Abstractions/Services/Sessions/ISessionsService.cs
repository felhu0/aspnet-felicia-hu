using Application.Common.Results;
using Application.Dtos.Sessions;

namespace Application.Abstractions.Services.Sessions;

public interface ISessionsService
{
    Task<Result> CreateSessionAsync(CreateSessionDto dto);
    Task<IEnumerable<SessionDto>> GetAllAsync();
    Task<Result> DeleteSessionAsync(int id);
}
