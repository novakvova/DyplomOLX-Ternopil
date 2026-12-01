namespace WebOlxAPI.Data.Seed;

public interface IDbSeeder
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}
