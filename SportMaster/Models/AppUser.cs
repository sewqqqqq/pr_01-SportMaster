namespace SportMaster.Models;

public sealed class AppUser
{
    public int UserId { get; init; }
    public int RoleId { get; init; }
    public string LastName { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string? MiddleName { get; init; }
    public string Login { get; init; } = string.Empty;
    public string RoleName { get; init; } = string.Empty;

    public string FullName => string.IsNullOrWhiteSpace(MiddleName)
        ? $"{LastName} {FirstName}"
        : $"{LastName} {FirstName} {MiddleName}";

    public static AppUser Guest { get; } = new()
    {
        UserId = 0,
        RoleId = 0,
        LastName = "Гость",
        FirstName = string.Empty,
        MiddleName = string.Empty,
        Login = string.Empty,
        RoleName = "Гость"
    };
}
