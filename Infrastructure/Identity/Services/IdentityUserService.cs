using Application.Abstractions.Services.Identity;
using Application.Dtos.Results;
using Infrastructure.Identity.Models;
using Infrastructure.Persistence.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Identity.Services;

public class IdentityUserService(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager, PersistenceContext context) : IUserService
{
    
    // Hämtar användarens uppgifter utifrån userId och skapar ett UserDetails objekt först när metoden anropas. Returnerar sedan resultatet som ett UserResult.
    public async Task<UserResult> GetUserDetailsAsync(string userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return UserResult.NotFound();

        // Skapar en DTO med de användaruppgifter som ska skickas vidare från servicen
        var userDetails = new UserDetails
        (
            user.Id,
            user.Email,
            user.FirstName,
            user.LastName,
            user.PhoneNumber,
            user.ImageUrl
        );

        return UserResult.Ok(user.Id, userDetails);
    }

    public async Task<UserResult> UpdateUserDetailsAsync(UserDetails userDetails)
    {
        ArgumentNullException.ThrowIfNull(userDetails);

        // Hämtar den befintliga användaren från databasen med id:t som finns i userDetails
        var user = await userManager.FindByIdAsync(userDetails.UserId);
        if (user is null)
            return UserResult.NotFound();

        // Uppdaterar den hämtade användaren med de nya värdena från userDetails
        user.FirstName = userDetails.FirstName;
        user.LastName = userDetails.LastName;
        user.PhoneNumber = userDetails.PhoneNumber;
        user.ImageUrl = userDetails.ImageUrl;

        var result = await userManager.UpdateAsync(user);
        return result.Succeeded
            ? UserResult.Ok()
            : UserResult.Failed(result.Errors.FirstOrDefault()?.Description ?? "Unable to save changes");
    }

    public async Task<UserResult> DeleteUserAsync(string userId)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(userId);

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return UserResult.NotFound();

        var membership = await context.Memberships.FirstOrDefaultAsync(x => x.UserId == userId);
        if (membership is not null)
        {
            context.Memberships.Remove(membership);
            await context.SaveChangesAsync();
        }

        var result = await userManager.DeleteAsync(user);
        return result.Succeeded
           ? UserResult.Ok()
           : UserResult.Failed(result.Errors.FirstOrDefault()?.Description ?? "Unable to save changes");
    }
}
