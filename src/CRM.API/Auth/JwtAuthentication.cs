using CRM.Application.Abstractions;
using CRM.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

namespace CRM.API.Auth;

public static class JwtAuthentication
{
    public static IServiceCollection AddCookieJwtAuthentication(
        this IServiceCollection services, IConfiguration configuration)
    {
        var jwt = configuration.GetSection(JwtOptions.Section).Get<JwtOptions>() ?? new JwtOptions();
        if (jwt.Key.Length < 32)
            throw new InvalidOperationException(
                "Set Jwt:Key (at least 32 random characters) with 'dotnet user-secrets' (see README.md).");

        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.Section));
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = jwt.Issuer,
                ValidAudience = jwt.Audience,
                IssuerSigningKey = jwt.SigningKey(),
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ClockSkew = TimeSpan.FromSeconds(30),
                NameClaimType = CrmClaims.Name,
                RoleClaimType = CrmClaims.Role
            };
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                 
                    var token = context.Request.Cookies[AuthCookie.Name];
                    if (string.IsNullOrEmpty(token)) context.NoResult();
                    else context.Token = token;
                    return Task.CompletedTask;
                },
                OnTokenValidated = async context =>
                {
                    
                    var users = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
                    var id = context.Principal?.FindFirst(CrmClaims.UserId)?.Value;
                    var stamp = context.Principal?.FindFirst(CrmClaims.Stamp)?.Value;
                    var user = Guid.TryParse(id, out var userId)
                        ? await users.GetAsync(userId, context.HttpContext.RequestAborted)
                        : null;
                    if (user is not { IsActive: true } || user.SecurityStamp.ToString() != stamp)
                        context.Fail("The session is no longer valid.");
                }
            };
        });

        
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
        return services;
    }
}
