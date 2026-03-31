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
        public int AuthorId { get; private set; }
        public int CategoryId { get; private set; }

        // Book Details
        public int TotalPages { get; private set; }
        public string? CoverImageUrl { get; private set; }
        public string EpubFileUrl { get; private set; } = default!;

        // Publishing Info
        public DateTime? PublishedAt { get; private set; }
        public bool IsPublished { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Stats
        public int ViewCount { get; private set; }
        public int ReadCount { get; private set; }
        public decimal AverageRating { get; private set; }
        public int RatingsCount { get; private set; }

        // 🔧 Navigation Properties
        public AuthorProfile.AuthorProfile Author { get; private set; } = default!;
        public Category.Category Category { get; private set; } = default!;
        public ICollection<ReadingSession.ReadingSession> ReadingSessions { get; private set; } = new List<ReadingSession.ReadingSession>();
        public ICollection<UserFavoriteBook.UserFavoriteBook> FavoritedBy { get; private set; } = new List<UserFavoriteBook.UserFavoriteBook>();
        public ICollection<Quote.Quote> Quotes { get; private set; } = new List<Quote.Quote>();

        // EF Constructor
        private Book() { }

        public Book(
            string title,
            int authorId,
            int categoryId,
            int totalPages,
            string epubFileUrl,
            string? description = null,
            string? coverImageUrl = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required", nameof(title));

            if (string.IsNullOrWhiteSpace(epubFileUrl))
                throw new ArgumentException("EPUB file URL is required", nameof(epubFileUrl));

            if (totalPages <= 0)
                throw new ArgumentException("Total pages must be positive", nameof(totalPages));

            Title = title;
            AuthorId = authorId;
            CategoryId = categoryId;
            TotalPages = totalPages;
            EpubFileUrl = epubFileUrl;
            Description = description;
            CoverImageUrl = coverImageUrl;
            IsPublished = false;
            ViewCount = 0;
            ReadCount = 0;
            AverageRating = 0;
            RatingsCount = 0;
            CreatedAt = DateTime.UtcNow;
        }

        // 📝 Update Methods
        public void UpdateInfo(
            string title,
            string? description,
            int categoryId,
            int totalPages,
            string? coverImageUrl)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title is required", nameof(title));

            if (totalPages <= 0)
                throw new ArgumentException("Total pages must be positive", nameof(totalPages));

            Title = title;
            Description = description;
            CategoryId = categoryId;
            TotalPages = totalPages;
            CoverImageUrl = coverImageUrl;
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
            var totalScore = AverageRating * RatingsCount;
            totalScore += newRating;
            RatingsCount++;
            AverageRating = totalScore / RatingsCount;
        }

        public void UpdateRating(decimal oldRating, decimal newRating)
        {
            if (RatingsCount == 0) return;
            var totalScore = AverageRating * RatingsCount;
            totalScore -= oldRating;
            totalScore += newRating;
            AverageRating = totalScore / RatingsCount;
        }

        public void RemoveRating(decimal oldRating)
        {
            if (RatingsCount <= 1)
            {
                AverageRating = 0;
                RatingsCount = 0;
                return;
            }
            var totalScore = AverageRating * RatingsCount;
            totalScore -= oldRating;
            RatingsCount--;
            AverageRating = totalScore / RatingsCount;
        }
    }
}