using CRM.Application.Abstractions;

namespace CRM.API.Auth;

public static class AuthCookie
{
    public const string Name = "crm_auth";
}

internal sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private string? Claim(string type) => accessor.HttpContext?.User.FindFirst(type)?.Value;

    public Guid UserId => Guid.TryParse(Claim("sub"), out var id) ? id : Guid.Empty;
    public string Role => Claim("role") ?? "";
    public Guid? ClientId => Guid.TryParse(Claim("client_id"), out var id) ? id : null;
}
