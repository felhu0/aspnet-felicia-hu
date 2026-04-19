using Application.Abstractions.Repositories.Bookings;
using Application.Abstractions.Repositories.Sessions;
using Application.Abstractions.Services.Booking;
using Application.Common.Results;
using Application.Dtos.Bookings;
using Domain.Entities;
using Domain.Exceptions;

namespace Infrastructure.Services;

public class BookingService(IBookingRepository bookingRepository, ISessionRepository sessionRepository) : IBookingService
{
    public async Task<Result> CreateBookingAsync(string userId, int sessionId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure(new Error("Booking.UserId", "User id is required."));

        var session = await sessionRepository.GetByIdAsync(sessionId);
        if (session is null)
            return Result.Failure(new Error("Booking.SessionNotFound", "Session not found."));

        var alreadyExists = await bookingRepository.ExistsAsync(userId, sessionId);
        if (alreadyExists)
            return Result.Failure(new Error("Booking.Exists", "You have already booked this session."));

        var bookingCount = await bookingRepository.CountBySessionAsync(sessionId);
        if (bookingCount >= session.MaxCapacity)
            return Result.Failure(new Error("Booking.Full", "This session is fully booked."));

        try
        {
            var booking = new Booking(userId, sessionId);

            await bookingRepository.AddAsync(booking);
            await bookingRepository.SaveChangesAsync();

            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(new Error("Booking.Invalid", ex.Message));
        }
    }

    public async Task<Result> CancelBookingAsync(string userId, int sessionId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return Result.Failure(new Error("Booking.UserId", "User id is required."));

        var booking = await bookingRepository.GetByUserAndSessionAsync(userId, sessionId);
        if (booking is null)
            return Result.Failure(new Error("Booking.NotFound", "Booking not found."));

        bookingRepository.Remove(booking);
        await bookingRepository.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<IEnumerable<UserBookingDto>> GetUserBookingsAsync(string userId)
    {
        var bookings = await bookingRepository.GetByUserAsync(userId);

        return bookings.Select(booking => new UserBookingDto
        {
            BookingId = booking.Id,
            SessionId = booking.SessionId,
            Title = booking.Session.Title,
            Instructor = booking.Session.Instructor,
            Date = booking.Session.Date,
            StartTime = booking.Session.StartTime,
            EndTime = booking.Session.EndTime,
            BookedAt = booking.CreatedAt
        });
    }
}
