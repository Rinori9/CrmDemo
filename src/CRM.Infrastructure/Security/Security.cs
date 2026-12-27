using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CRM.Application.Abstractions;
using CRM.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CRM.Infrastructure.Security;

public sealed class JwtOptions
{
    public const string Section = "Jwt";
    public string Issuer { get; set; } = "crm-api";
    public string Audience { get; set; } = "crm-web";
    public string Key { get; set; } = "";
    public int ExpiryMinutes { get; set; } = 60;

    public SymmetricSecurityKey SigningKey() => new(Encoding.UTF8.GetBytes(Key));
}

public static class CrmClaims
{
    public const string UserId = "sub";
    public const string Name = "name";
    public const string Role = "role";
    public const string ClientId = "client_id";
    public const string Stamp = "stamp";
}


internal sealed class IdentityPasswordHasher : IPasswordHasher
{
    private static readonly PasswordHasher<object> Hasher = new();
    private static readonly object Subject = new();

    public string Hash(string password) => Hasher.HashPassword(Subject, password);

    public bool Verify(string hash, string password) =>
        Hasher.VerifyHashedPassword(Subject, hash, password) != PasswordVerificationResult.Failed;
}

internal sealed class JwtTokenService(IOptions<JwtOptions> options, TimeProvider clock) : ITokenService
{
    public AccessToken Create(User user)
    {
        var jwt = options.Value;
        var now = clock.GetUtcNow().UtcDateTime;
        var expires = now.AddMinutes(jwt.ExpiryMinutes);
        List<Claim> claims =
        [
            new(CrmClaims.UserId, user.Id.ToString()),
            new(CrmClaims.Name, user.FullName),
            new(CrmClaims.Role, user.Role!.Name),
            new(CrmClaims.Stamp, user.SecurityStamp.ToString())
        ];
        if (user.ClientId is { } clientId) claims.Add(new(CrmClaims.ClientId, clientId.ToString()));

        var token = new JwtSecurityToken(jwt.Issuer, jwt.Audience, claims, now, expires,
            new SigningCredentials(jwt.SigningKey(), SecurityAlgorithms.HmacSha256));
        return new AccessToken(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
