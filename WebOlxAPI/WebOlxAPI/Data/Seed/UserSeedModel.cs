namespace WebOlxAPI.Data.Seed;

public record UserSeedModel
{
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string? PhoneNumber { get; init; }
    public string? Image { get; init; }
    public List<string> Roles { get; init; } = [];
}
