namespace CRM.Application.Common;

public sealed class NotFoundException(string what) : Exception($"{what} was not found.");
public sealed class ConflictException(string message) : Exception(message);
public sealed class ForbiddenException(string message = "You do not have permission to do this.") : Exception(message);
public sealed class ValidationException(string message) : Exception(message);
public sealed class AuthenticationFailedException() : Exception("Invalid email or password.");
