using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Entities;
using Microsoft.EntityFrameworkCore;

using Domain.Entities.ReaderProfile;
using Domain.Entities.AuthorProfile;
using Domain.Entities.Book;
using Domain.Entities.Category;
using Domain.Entities.ReadingSession;
using Domain.Entities.UserFavoriteBook;
using Domain.Entities.Quote;
using Domain.Entities.Notification;
using Domain.Entities.PublisherRequest;
using Domain.Entities.Discount;
using DiscountEntity = Domain.Entities.Discount.Discount;


using static System.Net.Mime.MediaTypeNames;
using Domain.Entities.UserEntity;
using Domain.Entities.BookPurchase;
using Domain.Entities.ReaderLevel;

namespace Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {


       
        public DbSet<User> Users => Set<User>();
        public DbSet<ReaderLevel> ReaderLevels => Set<ReaderLevel>();
        public DbSet<ReaderProfile> ReaderProfiles => Set<ReaderProfile>();
        public DbSet<ReadingLog> ReadingLogs => Set<ReadingLog>();
        public DbSet<AuthorProfile> AuthorProfiles => Set<AuthorProfile>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<ReadingSession> ReadingSessions => Set<ReadingSession>();
        public DbSet<UserFavoriteBook> UserFavoriteBooks => Set<UserFavoriteBook>();
        public DbSet<Quote> Quotes => Set<Quote>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<PublisherRequest> PublisherRequests => Set<PublisherRequest>();
        public DbSet<Domain.Entities.Otp.OtpCode> OtpCodes => Set<Domain.Entities.Otp.OtpCode>();
        public DbSet<Domain.Entities.BookReview.BookReview> BookReviews => Set<Domain.Entities.BookReview.BookReview>();
        public DbSet<Domain.Entities.Language.Language> Languages => Set<Domain.Entities.Language.Language>();
        public DbSet<Domain.Entities.Report.Report> Reports => Set<Domain.Entities.Report.Report>();
        public DbSet<Domain.Entities.Report.ReportReason> ReportReasons => Set<Domain.Entities.Report.ReportReason>();
        public DbSet<Domain.Entities.AppSetting.AppSetting> AppSettings => Set<Domain.Entities.AppSetting.AppSetting>();
        public DbSet<Domain.Entities.Avatar.Avatar> Avatars => Set<Domain.Entities.Avatar.Avatar>();
        public DbSet<DiscountEntity> Discounts => Set<DiscountEntity>();
        public DbSet<DiscountUsage> DiscountUsages => Set<DiscountUsage>();
        public DbSet<TokenTransaction> TokenTransactions => Set<TokenTransaction>();
        public DbSet<Domain.Entities.BookComment.BookComment> BookComments => Set<Domain.Entities.BookComment.BookComment>();
        public DbSet<Domain.Entities.BookComment.CommentVote> CommentVotes => Set<Domain.Entities.BookComment.CommentVote>();
        public DbSet<QuoteVote> QuoteVotes => Set<QuoteVote>();
        public DbSet<BlacklistedToken> BlacklistedTokens => Set<BlacklistedToken>();
        public DbSet<BookPurchase> BookPurchases => Set<BookPurchase>();
        
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Apply all configurations from the assembly
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            // Fix SQL Server multiple cascade paths errors for new discount entities
            modelBuilder.Entity<DiscountUsage>()
                .HasOne(du => du.User)
                .WithMany()
                .HasForeignKey(du => du.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TokenTransaction>()
                .HasOne(tt => tt.User)
                .WithMany()
                .HasForeignKey(tt => tt.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }

    }
}
