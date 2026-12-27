using CRM.API.Auth;
using CRM.Application.Auth;
using CRM.Application.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CRM.API.Controllers;

[ApiController, Route("api/auth")]
public sealed class AuthController(AuthService auth, IWebHostEnvironment environment) : ControllerBase
{
    [HttpPost("login"), AllowAnonymous, EnableRateLimiting("login")]
    public async Task<UserDto> Login(LoginRequest request, CancellationToken ct)
    {
        var result = await auth.LoginAsync(request, ct);
        var options = CookieOptions();
        options.Expires = result.Token.ExpiresAtUtc;
        Response.Cookies.Append(AuthCookie.Name, result.Token.Value, options);
        return result.User;
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        await auth.LogoutAsync(ct);
        Response.Cookies.Delete(AuthCookie.Name, CookieOptions());
        return NoContent();
    }

    [HttpGet("me")]
    public Task<UserDto> Me(CancellationToken ct) => auth.GetCurrentAsync(ct);

    private CookieOptions CookieOptions() => new()
    {
        HttpOnly = true,
        // Plain HTTP is tolerated only for local development.
        Secure = Request.IsHttps || !environment.IsDevelopment(),
        SameSite = SameSiteMode.Strict,
        Path = "/"
    };
}
