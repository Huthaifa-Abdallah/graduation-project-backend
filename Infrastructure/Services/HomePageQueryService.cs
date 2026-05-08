using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions;
using Infrastructure.Data;
using Infrastructure.Repos;
using Microsoft.EntityFrameworkCore;

using BookEntity = Domain.Entities.Book.Book;
using CategoryEntity = Domain.Entities.Category.Category;

namespace Infrastructure.Services
{
    /// <summary>
    /// Runs home-page queries in parallel by creating a separate, short-lived
    /// DbContext for each query via IDbContextFactory.
    /// </summary>
    public class HomePageQueryService : IHomePageQueryService
    {
        private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

        public HomePageQueryService(IDbContextFactory<ApplicationDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<HomePageRawData> GetHomePageDataAsync(CancellationToken ct)
        {
            // ── Run the four independent queries in PARALLEL ──────────────
            // Each task gets its own DbContext, so they are fully thread-safe.
            var trendingTask = RunBookQueryAsync(
                db => new BookRepository(db).GetTrendingBooksAsync(10, ct));

            var newlyAddedTask = RunBookQueryAsync(
                db => new BookRepository(db).GetNewlyAddedBooksAsync(7, 10, ct));

            var recommendedTask = RunBookQueryAsync(
                db => new BookRepository(db).GetRecommendedBooksAsync(10, ct));

            var categoriesTask = RunCategoryQueryAsync(
                db => new CategoryRepository(db).GetAllAsync(true, ct));

            await Task.WhenAll(trendingTask, newlyAddedTask, recommendedTask, categoriesTask);

            var trendingBooks = await trendingTask;
            var newlyAddedBooks = await newlyAddedTask;
            var recommendedBooks = await recommendedTask;
            var categories = await categoriesTask;

            // ── Fetch top books per category (depends on the categories result) ──
            var activeCategories = categories.Where(c => c.IsActive).Take(5).ToList();
            var topBooksForCategories = new List<BookEntity>();

            if (activeCategories.Any())
            {
                var topCategoriesIds = activeCategories.Select(c => c.Id).ToList();

                await using var db = await _dbFactory.CreateDbContextAsync(ct);
                var bookRepo = new BookRepository(db);
                topBooksForCategories = await bookRepo.GetTopBooksByCategoriesAsync(topCategoriesIds, 5, ct);
            }

            return new HomePageRawData(
                TrendingBooks: trendingBooks,
                NewlyAddedBooks: newlyAddedBooks,
                RecommendedBooks: recommendedBooks,
                Categories: categories,
                TopBooksForCategories: topBooksForCategories);
        }

        // ── Helpers ──────────────────────────────────────────────────────
        private async Task<List<BookEntity>> RunBookQueryAsync(
            System.Func<ApplicationDbContext, Task<List<BookEntity>>> query)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            return await query(db);
        }

        private async Task<List<CategoryEntity>> RunCategoryQueryAsync(
            System.Func<ApplicationDbContext, Task<List<CategoryEntity>>> query)
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            return await query(db);
        }
    }
}
