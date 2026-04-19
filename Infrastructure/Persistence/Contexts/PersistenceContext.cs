using Domain.Entities;
using Infrastructure.Identity.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Contexts;

public class PersistenceContext(DbContextOptions<PersistenceContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<Membership> Memberships { get; set; } = null!;
    public DbSet<SupportRequest> Support { get; set; } = null!;
    public DbSet<Session> Sessions { get; set; } = null!;
    public DbSet<Booking> Bookings { get; set; } = null!;

    // Skriver över basklassens OnModelCreating för att behålla Identitys konfiguration och samtidigt lägga till egna entity-konfigurationer.
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(PersistenceContext).Assembly);
    }
}
