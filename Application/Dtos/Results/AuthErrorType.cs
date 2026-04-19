namespace Application.Dtos.Results;

public enum AuthErrorType
{
    InvalidCredentials,
    RequireTwoFactorAuth,
    LockedOut,
    NotAllowed,
    Error
}
