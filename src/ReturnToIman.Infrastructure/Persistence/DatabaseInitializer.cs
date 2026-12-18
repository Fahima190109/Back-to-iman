using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ReturnToIman.Domain.Entities;

namespace ReturnToIman.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    /// <summary>
    /// Applies pending migrations (relational providers only) and seeds the default categories
    /// shown on the home page.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DatabaseInitializer));

        if (db.Database.IsRelational())
        {
            logger.LogInformation("Applying database migrations...");
            await db.Database.MigrateAsync(ct);
        }
        else
        {
            await db.Database.EnsureCreatedAsync(ct);
        }

        if (await db.Categories.AnyAsync(ct))
            return;

        db.Categories.AddRange(
            new Category("Journey to Islam", "🕌", "Stories of people who embraced Islam."),
            new Category("Repentance & Tawbah", "🤲", "Turning back to Allah after drifting away."),
            new Category("Finding Peace", "🌿", "Finding tranquillity through faith."),
            new Category("Quran & Guidance", "📖", "How the Quran changed a life."),
            new Category("Family & Faith", "👨‍👩‍👧", "Faith within the family."),
            new Category("Overcoming Challenges", "⛰️", "Holding on to iman through hardship."));

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Seeded default categories.");
    }
}
