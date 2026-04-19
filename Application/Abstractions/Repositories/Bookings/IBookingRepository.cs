using Application.Abstractions.Services;
using Domain.Entities;

namespace Application.Abstractions.Repositories.Bookings;

public interface IBookingRepository : IBaseRepository<Booking>
{
    Task<IEnumerable<Booking>> GetByUserAsync(string userId);
    Task<Booking?> GetByUserAndSessionAsync(string userId, int sessionId);
    Task<bool> ExistsAsync(string userId, int sessionId);
    Task<int> CountBySessionAsync(int sessionId);
}
