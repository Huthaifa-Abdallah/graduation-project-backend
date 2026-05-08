using Domain.Entities.Discount;
using DiscountEntity = Domain.Entities.Discount.Discount;
using Domain.Entities.Notification;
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
    /// <summary>
    /// SRS Section 6.2 & 9.2: Background job handling discount lifecycle transitions.
    /// Approved → Active (when StartDate is reached)
    /// Active → Expired (when EndDate is reached)
    /// Runs at minimum once per minute per SRS Section 9.2.
    /// </summary>
    public class DiscountLifecycleService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DiscountLifecycleService> _logger;

        public DiscountLifecycleService(IServiceProvider serviceProvider, ILogger<DiscountLifecycleService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Discount Lifecycle Service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ActivateApprovedDiscountsAsync(stoppingToken);
                    await ExpireActiveDiscountsAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred in Discount Lifecycle Service.");
                }

                // SRS Section 9.2: Must run at minimum once per minute
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }

            _logger.LogInformation("Discount Lifecycle Service is stopping.");
        }

        /// <summary>
        /// Transition: Approved → Active (when StartDate is reached)
        /// SRS Section 6.2 & Section 8 (notify author on activation)
        /// </summary>
        private async Task ActivateApprovedDiscountsAsync(CancellationToken ct)
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var now = DateTime.UtcNow;
            var discountsToActivate = await db.Set<DiscountEntity>()
                .Include(d => d.Book)
                    .ThenInclude(b => b.Author)
                        .ThenInclude(a => a.User)
                .Where(d => d.Status == DiscountStatus.Approved && d.StartDate <= now)
                .ToListAsync(ct);

            if (discountsToActivate.Any())
            {
                _logger.LogInformation("Activating {Count} approved discounts.", discountsToActivate.Count);

                foreach (var discount in discountsToActivate)
                {
                    discount.Activate();

                    // SRS Section 8: Notify author that discount is now live
                    var notification = new Notification(
                        discount.Book.Author.UserId,
                        NotificationType.DiscountActivated,
                        "Discount Now Active! 🎉",
                        $"Your discount for '{discount.Book.Title}' is now active."
                    );
                    await db.Notifications.AddAsync(notification, ct);
                }

                await db.SaveChangesAsync(ct);
            }
        }

        /// <summary>
        /// Transition: Active → Expired (when EndDate is reached)
        /// SRS Section 6.2 & Section 8 (notify author on expiry)
        /// </summary>
        private async Task ExpireActiveDiscountsAsync(CancellationToken ct)
        {
            using var scope = _serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var now = DateTime.UtcNow;
            var discountsToExpire = await db.Set<DiscountEntity>()
                .Include(d => d.Book)
                    .ThenInclude(b => b.Author)
                        .ThenInclude(a => a.User)
                .Where(d => d.Status == DiscountStatus.Active && d.EndDate < now)
                .ToListAsync(ct);

            if (discountsToExpire.Any())
            {
                _logger.LogInformation("Expiring {Count} active discounts.", discountsToExpire.Count);

                foreach (var discount in discountsToExpire)
                {
                    discount.Expire();

                    // SRS Section 8: Notify author that discount has expired
                    var notification = new Notification(
                        discount.Book.Author.UserId,
                        NotificationType.DiscountExpired,
                        "Discount Expired",
                        $"Your discount for '{discount.Book.Title}' has expired."
                    );
                    await db.Notifications.AddAsync(notification, ct);
                }

                await db.SaveChangesAsync(ct);
            }
        }
    }
}
