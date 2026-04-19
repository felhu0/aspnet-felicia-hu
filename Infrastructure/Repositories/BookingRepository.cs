using Application.Abstractions.Repositories.Bookings;
using Domain.Entities;
using Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookingRepository(PersistenceContext context) : BaseRepository<Booking>(context), IBookingRepository
{
    public async Task<int> CountBySessionAsync(int sessionId)
    {
        return await _dbSet
            .CountAsync(x => x.SessionId == sessionId);
    }

    public async Task<bool> ExistsAsync(string userId, int sessionId)
    {
        return await _dbSet
            .AnyAsync(x => x.UserId == userId && x.SessionId == sessionId);
    }

    public async Task<Booking?> GetByUserAndSessionAsync(string userId, int sessionId)
    {
        return await _dbSet
            .FirstOrDefaultAsync(x => x.UserId == userId && x.SessionId == sessionId);
    }

    public async Task<IEnumerable<Booking>> GetByUserAsync(string userId)
    {
        return await _dbSet
            .Include(x => x.Session)
            .Where(x => x.UserId == userId)
            .ToListAsync();
    }
}
