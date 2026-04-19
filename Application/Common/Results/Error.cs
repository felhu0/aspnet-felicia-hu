namespace Application.Common.Results;

public sealed record Error(string code, string message)
{
    public static readonly Error None = new("none", "");
}
