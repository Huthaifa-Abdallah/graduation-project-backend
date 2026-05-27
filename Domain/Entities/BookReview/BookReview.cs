using System;

namespace Domain.Entities.BookReview
{
    public class BookReview
    {
        public int Id { get; private set; }
        public int ReaderProfileId { get; private set; }
        public int BookId { get; private set; }
        public decimal Rating { get; private set; }
        public string? Text { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        // Navigation Properties (can be attached later if needed, but defining properties for EF)
        public ReaderProfile.ReaderProfile ReaderProfile { get; private set; } = default!;
        public Book.Book Book { get; private set; } = default!;

        private BookReview() { }

        public BookReview(int readerProfileId, int bookId, decimal rating, string? text)
        {
            if (rating < 0.5m || rating > 5.0m || rating % 0.5m != 0)
                throw new ArgumentException("Rating must be between 0.5 and 5.0 in steps of 0.5", nameof(rating));

            ReaderProfileId = readerProfileId;
            BookId = bookId;
            Rating = rating;
            Text = text;
            CreatedAt = DateTime.UtcNow;
        }

        public void UpdateReview(decimal newRating, string? newText)
        {
            if (newRating < 0.5m || newRating > 5.0m || newRating % 0.5m != 0)
                throw new ArgumentException("Rating must be between 0.5 and 5.0 in steps of 0.5", nameof(newRating));

            Rating = newRating;
            Text = newText;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
