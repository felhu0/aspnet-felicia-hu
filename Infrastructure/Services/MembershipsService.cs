using Application.Abstractions.Services.Membership;
using Application.Common.Results;
using Application.Dtos.Membership;
using Domain.Entities;
using Domain.Exceptions;
using Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class MembershipsService(PersistenceContext context) : IMembershipsService
{
    private readonly PersistenceContext _context = context;
    public async Task<Result> CreateMembershipAsync(string userId, string membershipType)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new ArgumentNullException(nameof(userId));

        // Kontrollerar om användaren redan har ett aktivt medlemskap. Jämför Membership tabellens UserId med id:t från den inloggade användaren.
        var existingMembership = await _context.Memberships
            .FirstOrDefaultAsync(x => x.UserId == userId && x.IsActive);

        if (existingMembership != null)
            return Result.Failure(new Error("Membership.Exists", "You already have an active membership"));

        try
        {
            // Skapar ett domänobjekt som validerar medlemskapets affärsregler,
            // till exempel att medlemskapstypen är giltig och sätter rätt pris.
            var membership = new Membership(userId, membershipType);

            _context.Memberships.Add(membership);
            await _context.SaveChangesAsync();

            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(new Error("Membership.Invalid", ex.Message));
        }


    }

    public async Task<Result<MembershipDto>> GetMembershipAsync(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            return Result<MembershipDto>.Failure(new Error("Membership.UserId", "User id is required"));

        var membership = await _context.Memberships
            .FirstOrDefaultAsync(x => x.UserId == userId && x.IsActive);

        if (membership is null)
            return Result<MembershipDto>.Failure(new Error("Membership.NotFound", "No active membership found"));

        var dto = new MembershipDto
        {
            UserId = membership.UserId,
            MembershipType = membership.MembershipType,
            Price = membership.Price,
            IsActive = membership.IsActive,
            Created = membership.Created
        };

        return Result<MembershipDto>.Success(dto);
    }
}
