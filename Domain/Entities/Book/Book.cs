using System;
using System.Collections.Generic;

namespace Domain.Entities.Book
{
    public class Book
    {
        public int Id { get; private set; }

        // Basic Info
        public string Title { get; private set; } = default!;
        public string? Description { get; private set; }
        public int? AuthorId { get; private set; }
        public string? ExternalAuthorName { get; private set; }
        public int CategoryId { get; private set; }
        public decimal Price { get; private set; }
        public string? License { get; private set; }
        public string Isbn { get; private set; } = default!;

        // Book Details
        public int TotalPages { get; private set; }
        public string? CoverImageUrl { get; private set; }
        public string EpubFileUrl { get; private set; } = default!;
        public int? LanguageId { get; private set; }

        // Publishing Info
        public DateTime? PublishedAt { get; private set; }
        public int? PublishedYear { get; private set; }
        public bool IsPublished { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Stats
        public int ViewCount { get; private set; }
        public int ReadCount { get; private set; }
        public decimal AverageRating { get; private set; }
        public int RatingsCount { get; private set; }

        public decimal TotalRatingScore { get; private set; }
        
        // 🔧 Navigation Properties
        public AuthorProfile.AuthorProfile Author { get; private set; } = default!;
        public Category.Category Category { get; private set; } = default!;
        public ICollection<ReadingSession.ReadingSession> ReadingSessions { get; private set; } = new List<ReadingSession.ReadingSession>();
        public ICollection<UserFavoriteBook.UserFavoriteBook> FavoritedBy { get; private set; } = new List<UserFavoriteBook.UserFavoriteBook>();
        public ICollection<Quote.Quote> Quotes { get; private set; } = new List<Quote.Quote>();
        public Language.Language? Language { get; private set; }
        public ICollection<BookReview.BookReview> Reviews { get; private set; } = new List<BookReview.BookReview>();
        public ICollection<Discount.Discount> Discounts { get; private set; } = new List<Discount.Discount>();

        // EF Constructor
        private Book() { }

        public Book(
            string title,
            string isbn,
            int? authorId,
            int categoryId,
            int totalPages,
            string epubFileUrl,
            decimal price,
            string? license = null,
            string? description = null,
            string? coverImageUrl = null,
            int? languageId = null,
            int? publishedYear = null,
            string? externalAuthorName = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required", nameof(title));

            if (string.IsNullOrWhiteSpace(isbn))
                throw new ArgumentException("ISBN is required", nameof(isbn));

            if (string.IsNullOrWhiteSpace(epubFileUrl))
                throw new ArgumentException("EPUB file URL is required", nameof(epubFileUrl));

            if (totalPages <= 0)
                throw new ArgumentException("Total pages must be positive", nameof(totalPages));

            if (price < 0)
                throw new ArgumentException("Price cannot be negative", nameof(price));

            if (!authorId.HasValue && string.IsNullOrWhiteSpace(externalAuthorName))
                throw new ArgumentException("Either AuthorId or ExternalAuthorName must be provided.");

            Title = title;
            Isbn = isbn;
            AuthorId = authorId;
            CategoryId = categoryId;
            TotalPages = totalPages;
            EpubFileUrl = epubFileUrl;
            Price = price;
            License = license;
            Description = description;
            CoverImageUrl = coverImageUrl;
            LanguageId = languageId;
            PublishedYear = publishedYear;
            ExternalAuthorName = externalAuthorName;
            IsPublished = false;
            ViewCount = 0;
            ReadCount = 0;
            AverageRating = 0;
            RatingsCount = 0;
            TotalRatingScore = 0;
            CreatedAt = DateTime.UtcNow;
        }

        // 📝 Update Methods
        public void UpdateInfo(
            string title,
            string isbn,
            string? description,
            int categoryId,
            int totalPages,
            string? coverImageUrl,
            int? languageId,
            int? publishedYear,
            decimal price,
            string? license,
            int? authorId,
            string epubFileUrl,
            string? externalAuthorName)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required", nameof(title));

            if (string.IsNullOrWhiteSpace(isbn))
                throw new ArgumentException("ISBN is required", nameof(isbn));

            if (string.IsNullOrWhiteSpace(epubFileUrl))
                throw new ArgumentException("EPUB file URL is required", nameof(epubFileUrl));

            if (totalPages <= 0)
                throw new ArgumentException("Total pages must be positive", nameof(totalPages));

            if (price < 0)
                throw new ArgumentException("Price cannot be negative", nameof(price));

            if (!authorId.HasValue && string.IsNullOrWhiteSpace(externalAuthorName))
                throw new ArgumentException("Either AuthorId or ExternalAuthorName must be provided.");

            Title = title;
            Isbn = isbn;
            Description = description;
            CategoryId = categoryId;
            TotalPages = totalPages;
            CoverImageUrl = coverImageUrl;
            LanguageId = languageId;
            PublishedYear = publishedYear;
            Price = price;
            License = license;
            AuthorId = authorId;
            EpubFileUrl = epubFileUrl;
            ExternalAuthorName = externalAuthorName;
        }

        // 📚 Publishing
        public void Publish()
        {
            if (IsPublished)
                throw new InvalidOperationException("Book is already published");

            IsPublished = true;
            PublishedAt = DateTime.UtcNow;
        }

        public void Unpublish()
        {
            IsPublished = false;
        }

        // 📊 Stats
        public void IncrementViewCount()
        {
            ViewCount++;
        }

        public void IncrementReadCount()
        {
            ReadCount++;
        }

        // ⭐ Rating Management
        public void AddRating(decimal newRating)
        {
            TotalRatingScore += newRating;
            RatingsCount++;
            AverageRating = TotalRatingScore / RatingsCount;
        }

        public void UpdateRating(decimal oldRating, decimal newRating)
        {
            if (RatingsCount == 0) return;
            TotalRatingScore = TotalRatingScore - oldRating + newRating;
            AverageRating = TotalRatingScore / RatingsCount;
        }

        public void RemoveRating(decimal oldRating)
        {
            TotalRatingScore -= oldRating;
            RatingsCount--;
            AverageRating = RatingsCount == 0 ? 0 : TotalRatingScore / RatingsCount;
        }

    }
}