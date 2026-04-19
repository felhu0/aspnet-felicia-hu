using Application.Dtos.Results;

namespace Application.Abstractions.Services.Identity;

public interface IUserService
{
    Task<UserResult> GetUserDetailsAsync(string userId);
    Task<UserResult> UpdateUserDetailsAsync(UserDetails userDetails);
    Task<UserResult> DeleteUserAsync(string userId);
}
