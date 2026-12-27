namespace CRM.Domain.Entities;

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public static class RoleNames
{
    public const string SuperAdmin = "SuperAdmin";
    public const string Manager = "Manager";
    public const string Client = "Client";

    /// <summary>Comma-separated list for role-based authorization attributes.</summary>
    public const string Staff = SuperAdmin + "," + Manager;

    public static readonly IReadOnlyList<Role> All =
    [
        new() { Id = 1, Name = SuperAdmin },
        new() { Id = 2, Name = Manager },
        new() { Id = 3, Name = Client }
    ];
}
