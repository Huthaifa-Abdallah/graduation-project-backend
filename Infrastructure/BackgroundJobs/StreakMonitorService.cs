using Domain.Entities.Notification;
using Domain.Entities.ReaderProfile;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.BackgroundJobs
{
    public class StreakMonitorService : BackgroundService
    {
        private readonly ILogger<StreakMonitorService> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        public StreakMonitorService(ILogger<StreakMonitorService> logger, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("StreakMonitorService is starting.");

            // Run every 1 hour realistically, but could be set to 24h depending on system needs.
            // Using 1 hour so it's responsive.
            using var timer = new PeriodicTimer(TimeSpan.FromHours(1));

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                _logger.LogInformation("StreakMonitorService is running health checks for Reader Streaks...");

                try
                {
                    await ProcessStreaksAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while processing streaks inside the Background Service.");
                }
            }
        }

        private async Task ProcessStreaksAsync(CancellationToken ct)
        {
            // Open a safe bridge to Scoped services inside this Singleton Background Service.
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var now = DateTime.UtcNow;
            
            // Fetch profiles that have an active streak and a LastReadDate.
            var activeProfiles = await db.Set<ReaderProfile>()
                .Where(p => p.CurrentStreak > 0 && p.LastReadDate != null)
                .ToListAsync(ct);

            int resetCount = 0;
            int warningCount = 0;

            foreach (var profile in activeProfiles)
            {
                var hoursSinceLastRead = (now - profile.LastReadDate!.Value).TotalHours;

                // Scenario 1: More than 48 hours -> The streak is officially broken!
                if (hoursSinceLastRead > 48)
                {
                    profile.ResetStreak();
                    db.Set<ReaderProfile>().Update(profile);
                    resetCount++;

                    // Create Notification for lost streak
                    var notification = new Notification(
                        userId: profile.UserId,
                        type: NotificationType.StreakWarning,
                        title: "Streak Lost! 😢",
                        message: "You haven't read for over 48 hours. Your reading streak has been reset. Read today to start a new streak!"
                    );
                    await db.Set<Notification>().AddAsync(notification, ct);
                }
                // Scenario 2: Between 24 and 48 hours -> About to lose streak! Send warning.
                else if (hoursSinceLastRead > 24)
                {
                    // Check if we already sent a warning in the last 24 hours to prevent spam.
                    var thresholdDate = now.AddHours(-24);
                    var alreadyWarned = await db.Set<Notification>()
                        .AnyAsync(n => n.UserId == profile.UserId 
                                       && n.Type == NotificationType.StreakWarning 
                                       && n.CreatedAt >= thresholdDate, ct);

                    if (!alreadyWarned)
                    {
                        var notification = new Notification(
                            userId: profile.UserId,
                            type: NotificationType.StreakWarning,
                            title: "Save your streak! 🔥",
                            message: "You haven't read anything today! Read for at least 5 minutes to keep your streak alive."
                        );
                        await db.Set<Notification>().AddAsync(notification, ct);
                        warningCount++;
                    }
                }
            }

            // Save all the resets and new notifications atomically
            if (resetCount > 0 || warningCount > 0)
            {
                await db.SaveChangesAsync(ct);
                _logger.LogInformation($"StreakMonitorService cycle completed: Resets: {resetCount}, Warnings Sent: {warningCount}");
            }
        }
    }
}
