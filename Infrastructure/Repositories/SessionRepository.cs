using Application.Abstractions.Repositories.Sessions;
using Domain.Entities;
using Infrastructure.Persistence.Contexts;

namespace Infrastructure.Repositories;

public class SessionRepository(PersistenceContext context) : BaseRepository<Session>(context), ISessionRepository
{
 
}
