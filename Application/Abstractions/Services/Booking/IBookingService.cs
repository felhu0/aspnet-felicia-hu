using Application.Common.Results;
using Application.Dtos.Bookings;

namespace Application.Abstractions.Services.Booking;

public interface IBookingService
{
    Task<Result> CreateBookingAsync(string userId, int sessionId);
    Task<Result> CancelBookingAsync(string userId, int sessionId);
    Task<IEnumerable<UserBookingDto>> GetUserBookingsAsync(string userId);
}
