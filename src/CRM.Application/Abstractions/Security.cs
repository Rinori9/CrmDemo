using CRM.Domain.Entities;

namespace CRM.Application.Abstractions;

public interface ICurrentUser
{
    Guid UserId { get; }
    string Role { get; }
    Guid? ClientId { get; }
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string hash, string password);
}

public sealed record AccessToken(string Value, DateTime ExpiresAtUtc);

public interface ITokenService
{
    AccessToken Create(User user);
}

public static class CurrentUserExtensions
{
    public static bool IsClient(this ICurrentUser user) => user.Role == RoleNames.Client;


    public static Guid? ClientScope(this ICurrentUser user) =>
        user.Role is RoleNames.SuperAdmin or RoleNames.Manager ? null : user.ClientId ?? Guid.Empty;
}
