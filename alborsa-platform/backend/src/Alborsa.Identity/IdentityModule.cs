namespace Alborsa.Identity;

public sealed record CurrentUser(Guid Id, string Email, IReadOnlyCollection<string> Roles);

public static class IdentityModule
{
    public const string UserPolicy = "user";
    public const string AdminPolicy = "admin";
}
