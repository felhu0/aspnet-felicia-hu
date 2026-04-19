namespace Domain.Exceptions;

public class InvalidSessionException(string message) : DomainException(message)
{
}
