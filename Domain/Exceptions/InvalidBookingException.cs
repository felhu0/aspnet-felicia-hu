namespace Domain.Exceptions;

public class InvalidBookingException(string message) : DomainException(message)
{
}
