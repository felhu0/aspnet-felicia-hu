using Domain.Exceptions;

namespace Domain.Entities;

// Representerar ett supportärende i domänlagret och säkerställer att objektet inte kan skapas med ogiltiga värden.
public class SupportRequest
{
    public int Id { get; private set; }
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string Phone { get; private set; } = null!;
    public string? Message { get; private set; }
    public DateTime Created { get; private set; }

    private SupportRequest() { }

    public SupportRequest(string firstName, string lastName, string email, string phone, string? message)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new InvalidSupportRequestException("First name is required.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new InvalidSupportRequestException("Last name is required.");

        if (string.IsNullOrWhiteSpace(email))
            throw new InvalidSupportRequestException("Email is required.");

        if (string.IsNullOrWhiteSpace(phone))
            throw new InvalidSupportRequestException("Phone number is required.");

        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        Message = message;
        Created = DateTime.UtcNow;
    }
}
