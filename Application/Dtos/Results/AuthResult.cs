namespace Application.Dtos.Results;

public sealed record AuthResult
// Inne i () definieras vilka värden objektet ska innehålla
(
    bool Succeded,
    string? ErrorMessage = null
)

// Inne i {} ligger metoder och annan logik som hör till typen, till exempel hjälpfunktioner för att skapa färdiga resultat som Ok, Failed och NotFound
{
    public static AuthResult Ok() => new(true);
    public static AuthResult Failed(string errorMessage) => new(false, errorMessage);
    public static AuthResult AlreadyExists() => new(true);
    public static AuthResult NotFound(string errorMessage = "User not found") => new(false, errorMessage);

}
