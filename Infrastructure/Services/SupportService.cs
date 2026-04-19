using Application.Abstractions.Services.Support;
using Application.Common.Results;
using Application.Dtos.Support;
using Domain.Entities;
using Domain.Exceptions;
using Infrastructure.Persistence.Contexts;

namespace Infrastructure.Services;

public class SupportService(PersistenceContext context) : ISupportService
{
    public async Task<Result> CreateSupportRequestAsync(CreateSupportDto dto)
    {
        try
        {
            // Skapar ett domänobjekt från DTO:n.
            // Domänobjektet validerar affärsreglerna i konstruktorn och kastar
            // InvalidSupportRequestException om något värde är ogiltigt.
            var supportRequest = new SupportRequest(
                dto.FirstName,
                dto.LastName,
                dto.Email,
                dto.Phone,
                dto.Message
            );

            // Lägger till domänobjektet i EF Cores context som en ny entitet
            // och sparar sedan ändringen i databasen.
            context.Support.Add(supportRequest);
            await context.SaveChangesAsync();

            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(new Error("Support.InvalidRequest", ex.Message));
        }
    }
}
