namespace Application.Dtos.Membership;

public class MembershipDto
{
    public string UserId { get; set; } = null!;
    public string MembershipType { get; set; } = null!;
    public decimal Price { get; set; }
    public DateTime Created { get; set; }
    public bool IsActive { get; set; }
}
