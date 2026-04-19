using Application.Common.Results;
using Application.Dtos.Membership;

namespace Application.Abstractions.Services.Membership;

public interface IMembershipsService
{
    Task<Result> CreateMembershipAsync(string userId, string membershipType);
    Task<Result<MembershipDto>> GetMembershipAsync(string userId);
}
