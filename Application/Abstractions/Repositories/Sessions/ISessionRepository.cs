using Domain.Entities;
using Application.Abstractions.Services;

namespace Application.Abstractions.Repositories.Sessions;

public interface ISessionRepository : IBaseRepository<Session>
{
    Task<IEnumerable<Session>> GetAllAsync();
}
