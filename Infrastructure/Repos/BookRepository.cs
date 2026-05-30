using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading;

using BookEntity = Domain.Entities.Book.Book;

namespace Infrastructure.Repos
{
    public class BookRepository : IBookRepository
    {
        private readonly ApplicationDbContext _db;

        public BookRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<BookEntity?> GetByIdAsync(int id, CancellationToken ct)
        {
            return _db.Books
                .FirstOrDefaultAsync(b => b.Id == id, ct);
        }

        public Task<BookEntity?> GetByIdWithDetailsAsync(int id, CancellationToken ct)
        {
            return _db.Books
                .Include(b => b.Author)
                    .ThenInclude(a => a.User)
                .Include(b => b.Category)
                .Include(b => b.Language)
                .FirstOrDefaultAsync(b => b.Id == id, ct);
        }

        public Task<int> CountAsync(CancellationToken ct)
        {
            return _db.Books.CountAsync(ct);
        }

        public async Task<(List<BookEntity> Items, int TotalCount)> GetPagedBooksAsync(int? categoryId, bool includeUnpublished, int pageNumber, int pageSize, CancellationToken ct)
        {
            var query = _db.Books
                .Include(b => b.Author)
                    .ThenInclude(a => a.User)
                .Include(b => b.Category)
                .AsQueryable();

            if (!includeUnpublished)
                query = query.Where(b => b.IsPublished);

            if (categoryId.HasValue)
                query = query.Where(b => b.CategoryId == categoryId.Value);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(b => b.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public Task<List<BookEntity>> GetPublishedAsync(CancellationToken ct)
        {
            return _db.Books
                .Include(b => b.Author)
                    .ThenInclude(a => a.User)
                .Include(b => b.Category)
                .Where(b => b.IsPublished)
                .OrderByDescending(b => b.PublishedAt)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task<List<BookEntity>> GetByAuthorIdAsync(int authorId, bool includeUnpublished, CancellationToken ct)
        {
            var query = _db.Books
                .Include(b => b.Category)
                .Where(b => b.AuthorId == authorId);

            if (!includeUnpublished)
                query = query.Where(b => b.IsPublished);

            return query
                .OrderByDescending(b => b.CreatedAt)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task<List<BookEntity>> GetByAuthorIdWithReviewsAsync(int authorId, bool includeUnpublished, CancellationToken ct)
        {
            var query = _db.Books
                .Include(b => b.Category)
                .Include(b => b.Reviews)
                .Where(b => b.AuthorId == authorId);

            if (!includeUnpublished)
                query = query.Where(b => b.IsPublished);

            return query
                .OrderByDescending(b => b.CreatedAt)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task<List<BookEntity>> GetByCategoryIdAsync(int categoryId, CancellationToken ct)
        {
            return _db.Books
                .Include(b => b.Author)
                    .ThenInclude(a => a.User)
                .Where(b => b.CategoryId == categoryId && b.IsPublished)
                .OrderByDescending(b => b.ViewCount)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<(List<BookEntity> Items, int TotalCount)> SearchBooksAsync(
            string searchTerm,
            int? categoryId,
            int? languageId,
            decimal? minimumRating,
            int pageNumber,
            int pageSize,
            CancellationToken ct)
        {
            var pattern = $"%{searchTerm}%";

            var query = _db.Books
                .Include(b => b.Author)
                    .ThenInclude(a => a.User)
                .Include(b => b.Category)
                .Where(b => b.IsPublished);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(b =>
                    EF.Functions.Like(b.Title, pattern) ||
                    EF.Functions.Like(b.Description ?? string.Empty, pattern) ||
                    (b.AuthorId.HasValue && b.Author != null && b.Author.User != null &&
                        (EF.Functions.Like(b.Author.User.FirstName + " " + b.Author.User.LastName, pattern) ||
                         EF.Functions.Like(b.Author.User.FirstName, pattern) ||
                         EF.Functions.Like(b.Author.User.LastName, pattern))) ||
                    (b.ExternalAuthorName != null && EF.Functions.Like(b.ExternalAuthorName, pattern))
                );
            }

            if (categoryId.HasValue)
                query = query.Where(b => b.CategoryId == categoryId.Value);

            if (languageId.HasValue)
                query = query.Where(b => b.LanguageId == languageId.Value);

            if (minimumRating.HasValue)
                query = query.Where(b => b.AverageRating >= minimumRating.Value);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderByDescending(b => b.ViewCount)
                .ThenByDescending(b => b.PublishedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .AsNoTracking()
                .ToListAsync(ct);

            return (items, totalCount);
        }

        public async Task AddAsync(BookEntity book, CancellationToken ct)
        {
            await _db.Books.AddAsync(book, ct);
        }

        public void Update(BookEntity book)
        {
            _db.Books.Update(book);
        }

        public void Remove(BookEntity book)
        {
            _db.Books.Remove(book);
        }

        public Task<bool> TitleExistsAsync(string title, int? excludeBookId, CancellationToken ct)
        {
            var query = _db.Books.Where(b => b.Title == title);

            if (excludeBookId.HasValue)
                query = query.Where(b => b.Id != excludeBookId.Value);

            return query.AnyAsync(ct);
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
        public Task<List<BookEntity>> GetTrendingBooksAsync(int count, CancellationToken ct)
        {
            return _db.Books
                .Include(b => b.Author)
                    .ThenInclude(a => a.User)
                .Include(b => b.Category)
                .Where(b => b.IsPublished)
                .OrderByDescending(b => b.ViewCount) // ترتيب تنازلي حسب المشاهدات
                .Take(count)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task<List<BookEntity>> GetNewlyAddedBooksAsync(int days, int count, CancellationToken ct)
        {
            var dateThreshold = DateTime.UtcNow.AddDays(-days);

            return _db.Books
                .Include(b => b.Author)
                    .ThenInclude(a => a.User)
                .Include(b => b.Category)
                .Where(b => b.IsPublished && b.PublishedAt >= dateThreshold)
                .OrderByDescending(b => b.PublishedAt)
                .Take(count)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task<List<BookEntity>> GetRecommendedBooksAsync(int count, CancellationToken ct)
        {
           
            return _db.Books
                .Include(b => b.Author)
                    .ThenInclude(a => a.User)
                .Include(b => b.Category)
                .Where(b => b.IsPublished)
                .OrderByDescending(b => b.ViewCount) // تجنب Guid.NewGuid() لأنها تسبب Table Scan بطيء جداً، الأفضل ترتيب حسب المشاهدات أو تاريخ النشر
                .Take(count)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<List<BookEntity>> GetTopBooksByCategoriesAsync(List<int> categoryIds, int topCount, CancellationToken ct)
        {
            var result = new List<BookEntity>();

            // Query each category individually to avoid loading all books into memory
            // and relying on client-side evaluation. With a small number of categories
            // (e.g. 5), this is exponentially faster and consumes O(1) memory.
            foreach (var categoryId in categoryIds)
            {
                var topBooks = await _db.Books
                    .Include(b => b.Category)
                    .Include(b => b.Author)
                        .ThenInclude(a => a.User)
                    .Where(b => b.CategoryId == categoryId && b.IsPublished)
                    .OrderByDescending(b => b.ViewCount)
                    .Take(topCount)
                    .AsNoTracking()
                    .ToListAsync(ct);
                    
                result.AddRange(topBooks);
            }

            return result;
        }

        public Task<List<BookEntity>> GetTopRatedBooksAsync(int count, CancellationToken ct)
        {
            return _db.Books
                .Include(b => b.Author)
                    .ThenInclude(a => a.User)
                .Include(b => b.Category)
                .Where(b => b.IsPublished)
                .OrderByDescending(b => b.AverageRating)
                .Take(count)
                .AsNoTracking()
                .ToListAsync(ct);
        }
    }
}