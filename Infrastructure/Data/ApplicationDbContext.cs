using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
<<<<<<< Updated upstream
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
=======
using Domain.Entities.ReaderProfile;
using Domain.Entities.AuthorProfile;
using Domain.Entities.Book;
using Domain.Entities.Category;
using Domain.Entities.ReadingSession;
using Domain.Entities.UserFavoriteBook;
using Domain.Entities.Quote;
using Domain.Entities.Notification;
using Domain.Entities.PublisherRequest;

>>>>>>> Stashed changes
using static System.Net.Mime.MediaTypeNames;

namespace Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {

<<<<<<< Updated upstream
        public DbSet<User> Users { get; set; } = default!;
=======
        public DbSet<User> Users => Set<User>();
        public DbSet<ReaderProfile> ReaderProfiles => Set<ReaderProfile>();
        public DbSet<AuthorProfile> AuthorProfiles => Set<AuthorProfile>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<ReadingSession> ReadingSessions => Set<ReadingSession>();
        public DbSet<UserFavoriteBook> UserFavoriteBooks => Set<UserFavoriteBook>();
        public DbSet<Quote> Quotes => Set<Quote>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<PublisherRequest> PublisherRequests => Set<PublisherRequest>();
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
>>>>>>> Stashed changes

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Apply all configurations from the assembly
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }

    }
}
