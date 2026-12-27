using System.ComponentModel.DataAnnotations;
using CRM.Application.Abstractions;
using CRM.Application.Common;
using CRM.Application.Users;

namespace CRM.Application.Auth;

public sealed class LoginRequest
{
    [Required, EmailAddress, StringLength(256)] public string Email { get; init; } = "";
    [Required, StringLength(128)] public string Password { get; init; } = "";
}

public sealed record LoginResult(AccessToken Token, UserDto User);

public sealed class AuthService(
    IUserRepository users, IPasswordHasher hasher, ITokenService tokens, ICurrentUser currentUser, IUnitOfWork unitOfWork)
{
    public async Task<LoginResult> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var user = await users.FindByEmailAsync(request.Email.Trim(), ct);
        if (user is null)
        {
           
            hasher.Hash(request.Password);
            throw new AuthenticationFailedException();
        }

        if (!hasher.Verify(user.PasswordHash, request.Password) || !user.IsActive)
            throw new AuthenticationFailedException();

        return new LoginResult(tokens.Create(user), UserDto.From(user));
    }

    public async Task<UserDto> GetCurrentAsync(CancellationToken ct) =>
        UserDto.From(await users.GetAsync(currentUser.UserId, ct) ?? throw new NotFoundException("User"));


    public async Task LogoutAsync(CancellationToken ct)
    {
        var user = await users.GetAsync(currentUser.UserId, ct);
        if (user is null) return;
        user.RevokeSessions();
        await unitOfWork.SaveChangesAsync(ct);
    }
}
