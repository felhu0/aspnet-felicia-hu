namespace Domain.Exceptions;

public class InvalidSupportRequestException(string message) : DomainException(message)
{
}
