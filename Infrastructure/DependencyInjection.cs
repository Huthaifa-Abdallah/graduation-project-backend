using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Data;
using Infrastructure.Repos;
using Infrastructure.Security;
using Infrastructure.Services;
using Application.Abstractions;
using Application.Security;


namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Database Context
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // DbContext Factory – allows creating short-lived DbContext instances
            // for parallel query execution (e.g. Home Page handler)
            services.AddDbContextFactory<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")),
                ServiceLifetime.Scoped);

            // Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IAuthorProfileRepository, AuthorProfileRepository>();
            services.AddScoped<IReaderProfileRepository, ReaderProfileRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IBookRepository, BookRepository>();
            services.AddScoped<IOtpRepository, OtpRepository>();
            services.AddScoped<IQuoteRepository, QuoteRepository>();
            services.AddScoped<INotificationRepository, NotificationRepository>();
            services.AddScoped<IPublisherRequestRepository, PublisherRequestRepository>();
            services.AddScoped<IUserFavoriteBookRepository, UserFavoriteBookRepository>();
            services.AddScoped<IReadingSessionRepository, ReadingSessionRepository>();
            services.AddScoped<IBookReviewRepository, BookReviewRepository>();
            services.AddScoped<ILanguageRepository, LanguageRepository>();
            services.AddScoped<IReportRepository, ReportRepository>();
            services.AddScoped<IAppSettingRepository, AppSettingRepository>();
            services.AddScoped<IAvatarRepository, AvatarRepository>();
            services.AddScoped<IReportReasonRepository, ReportReasonRepository>();
            services.AddScoped<IDiscountRepository, DiscountRepository>();
            services.AddScoped<IDiscountUsageRepository, DiscountUsageRepository>();
            services.AddScoped<ITokenTransactionRepository, TokenTransactionRepository>();
            services.AddScoped<IBookCommentRepository, BookCommentRepository>();
            services.AddScoped<ICommentVoteRepository, CommentVoteRepository>();
            services.AddScoped<IQuoteVoteRepository, QuoteVoteRepository>();
            services.AddScoped<IBookPurchaseRepository, BookPurchaseRepository>();
            services.AddScoped<IReaderLevelRepository, ReaderLevelRepository>();
            services.AddScoped<IBlacklistedTokenRepository, BlacklistedTokenRepository>();
            // Services (Security, Email, etc.)
            services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
            services.AddScoped<IJwtProvider, JwtProvider>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IHomePageQueryService, HomePageQueryService>();

            // AI Chat Service (Gemini)
            services.AddHttpClient("Gemini", client =>
            {
                client.Timeout = TimeSpan.FromSeconds(30);
            });
            services.AddScoped<IAiChatService, GeminiService>();

            // Background Jobs
            services.AddHostedService<Infrastructure.BackgroundJobs.StreakMonitorService>();
            services.AddHostedService<Infrastructure.BackgroundJobs.DiscountLifecycleService>();

            return services;
        }
    }
}
