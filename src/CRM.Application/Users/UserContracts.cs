using System.ComponentModel.DataAnnotations;
using CRM.Domain.Entities;

namespace CRM.Application.Users;

public static class PasswordPolicy
{
    public const string Pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{10,128}$";
    public const string Message = "Password needs at least 10 characters with upper case, lower case and a digit.";
}

public sealed class CreateUserRequest
{
    [Required, StringLength(150)] public string FullName { get; init; } = "";
    [Required, EmailAddress, StringLength(256)] public string Email { get; init; } = "";
    [Required, RegularExpression(PasswordPolicy.Pattern, ErrorMessage = PasswordPolicy.Message)]
    public string Password { get; init; } = "";
    [Required] public string Role { get; init; } = "";
    public Guid? ClientId { get; init; }
}

public sealed class UpdateUserRequest
{
    [Required, StringLength(150)] public string FullName { get; init; } = "";
    [Required, EmailAddress, StringLength(256)] public string Email { get; init; } = "";
    [Required] public string Role { get; init; } = "";
    public Guid? ClientId { get; init; }
    public bool IsActive { get; init; }
}

public sealed class ResetPasswordRequest
{
    [Required, RegularExpression(PasswordPolicy.Pattern, ErrorMessage = PasswordPolicy.Message)]
    public string Password { get; init; } = "";
}

public sealed record UserDto(
    Guid Id, string FullName, string Email, string Role, Guid? ClientId, string? ClientName, bool IsActive)
{
    public static UserDto From(User u) =>
        new(u.Id, u.FullName, u.Email, u.Role?.Name ?? "", u.ClientId, u.Client?.CompanyName, u.IsActive);
}

public sealed record StaffDto(Guid Id, string Name, string Role);
