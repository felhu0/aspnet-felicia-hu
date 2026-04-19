using System.ComponentModel.DataAnnotations;

namespace Presentation.WebApp.Models.Support;

public class ContactForm
{
    [Display(Name = "First Name *")]
    [Required(ErrorMessage = "First name is required.")]
    public string FirstName { get; set; } = null!;

    [Display(Name = "Last Name *")]
    [Required(ErrorMessage = "Last name is required.")]
    public string LastName { get; set; } = null!;

    [Display(Name = "Email Address *")]
    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = null!;

    [Display(Name = "Phone Number *")]
    [Required(ErrorMessage = "Phone number is required.")]
    [Phone(ErrorMessage = "Please enter a valid phone number.")]
    public string Phone { get; set; } = null!;

    [Display(Name = "Message")]
    public string? Message { get; set; }

    public string? ErrorMessage { get; set; }
}
