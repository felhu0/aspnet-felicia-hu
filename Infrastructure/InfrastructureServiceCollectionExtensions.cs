using Application.Abstractions.Repositories.Bookings;
using Application.Abstractions.Repositories.Sessions;
using Application.Abstractions.Services.Booking;
using Application.Abstractions.Services.Membership;
using Application.Abstractions.Services.Sessions;
using Application.Abstractions.Services.Support;
using Infrastructure.Identity.Extensions;
using Infrastructure.Persistence.Extensions;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddPersistence(configuration, environment);
        services.AddIdentity(configuration);

        services.AddScoped<IMembershipsService, MembershipsService>();
        services.AddScoped<ISupportService, SupportService>();
        services.AddScoped<ISessionsService, SessionsService>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<IBookingService, BookingService>();

        return services;
    }
}
