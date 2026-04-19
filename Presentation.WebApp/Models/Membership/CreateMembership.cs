using System.ComponentModel.DataAnnotations;

namespace Presentation.WebApp.Models.Membership;

public class CreateMembership
{
    [Required(ErrorMessage = "You must choose a membership")]
    public string MembershipType { get; set; } = null!;
   
}
