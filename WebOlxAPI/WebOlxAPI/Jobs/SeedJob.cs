using Quartz;
using WebOlxAPI.Data.Seed;

namespace WebOlxAPI.Jobs;

/// <summary>Runs once in the background at startup: applies migrations and seeds roles and users.</summary>
[DisallowConcurrentExecution]
public class SeedJob(IDbSeeder seeder, ILogger<SeedJob> logger) : IJob
{
    public static readonly JobKey Key = new(nameof(SeedJob));

    public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken)
    {
        logger.LogInformation("Database seed started");
        try
        {
            await seeder.SeedAsync(cancellationToken);
            logger.LogInformation("Database seed finished");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Database seed failed");
            throw new JobExecutionException(ex);
        }
    }
}
