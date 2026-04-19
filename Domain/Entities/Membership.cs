using Domain.Exceptions;

namespace Domain.Entities;

public class Membership
{
    public int Id { get; private set; }
    public string UserId { get; private set; } = null!;
    public string MembershipType { get; private set; } = null!;
    public decimal Price { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime Created { get; private set; }

    private Membership() { }

    public Membership(string userId, string membershipType)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new InvalidMembershipException("User id is required.");

        if (string.IsNullOrWhiteSpace(membershipType))
            throw new InvalidMembershipException("Membership type is required.");

        var normalizedType = membershipType.Trim().ToLower();

        if (normalizedType != "standard" && normalizedType != "premium")
            throw new InvalidMembershipException("Invalid membership type.");

        UserId = userId;
        MembershipType = normalizedType;
        Price = normalizedType == "standard" ? 495.00m : 595.00m;
        Created = DateTime.UtcNow;
        IsActive = true;
    }
}
