namespace Domain.Exceptions;

public class InvalidMembershipException(string message) : DomainException(message)
{
}
