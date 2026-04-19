namespace Presentation.WebApp.Areas.Account.Models;

public class AccountMembershipViewModel
{
    public string MembershipType { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool IsActive { get; set; }
    public DateTime Created { get; set; }
    public string? ErrorMessage { get; set; }
}
