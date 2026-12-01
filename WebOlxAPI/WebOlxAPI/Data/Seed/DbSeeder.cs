using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebOlxAPI.Constants;
using WebOlxAPI.Data.Entities.Identity;

namespace WebOlxAPI.Data.Seed;

public class DbSeeder(
    AppDbContext context,
    UserManager<UserEntity> userManager,
    RoleManager<RoleEntity> roleManager,
    ILogger<DbSeeder> logger) : IDbSeeder
{
    private static readonly string UsersFilePath =
        Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "users.json");

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await context.Database.MigrateAsync(cancellationToken);

        await SeedRolesAsync();
        await SeedUsersAsync(cancellationToken);
    }

    private async Task SeedRolesAsync()
    {
        foreach (var roleName in Roles.All)
        {
            if (await roleManager.RoleExistsAsync(roleName))
                continue;

            var result = await roleManager.CreateAsync(new RoleEntity(roleName));
            LogResult(result, "role", roleName);
        }
    }

    private async Task SeedUsersAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(UsersFilePath))
        {
            logger.LogWarning("Seed file {Path} not found, skipping users", UsersFilePath);
            return;
        }

        await using var stream = File.OpenRead(UsersFilePath);
        var users = await JsonSerializer.DeserializeAsync<List<UserSeedModel>>(stream, JsonOptions, cancellationToken) ?? [];

        foreach (var model in users)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (await userManager.FindByEmailAsync(model.Email) is not null)
                continue;

            var user = new UserEntity
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true,
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.PhoneNumber,
                Image = model.Image,
            };

            var result = await userManager.CreateAsync(user, model.Password);
            LogResult(result, "user", model.Email);
            if (!result.Succeeded)
                continue;

            var roles = model.Roles.Count > 0 ? model.Roles : [Roles.User];
            result = await userManager.AddToRolesAsync(user, roles);
            LogResult(result, "roles for user", model.Email);
        }
    }

    private void LogResult(IdentityResult result, string what, string name)
    {
        if (result.Succeeded)
        {
            logger.LogInformation("Seeded {What} {Name}", what, name);
            return;
        }

        logger.LogError("Failed to seed {What} {Name}: {Errors}", what, name,
            string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
