using System;

namespace Domain.Entities.ReadingSession
{
    public class ReadingSession
    {
        public int Id { get; private set; }
        public int ReaderProfileId { get; private set; }
        public int BookId { get; private set; }

        // Session Info
        public int CurrentPage { get; private set; }
        public int TotalPages { get; private set; }
        public DateTime StartedAt { get; private set; }
        public DateTime? LastReadAt { get; private set; }
        public int TotalReadingTimeMinutes { get; private set; }
        public bool IsCompleted { get; private set; }

        // 🔧 Navigation Properties
        public ReaderProfile.ReaderProfile ReaderProfile { get; private set; } = default!;
        public Book.Book Book { get; private set; } = default!;

        // EF Constructor
        private ReadingSession() { }

        public ReadingSession(int readerProfileId, int bookId, int totalPages)
        {
            if (totalPages <= 0)
                throw new ArgumentException("Total pages must be positive", nameof(totalPages));

            ReaderProfileId = readerProfileId;
            BookId = bookId;
            CurrentPage = 1;
            TotalPages = totalPages;
            StartedAt = DateTime.UtcNow;
            LastReadAt = DateTime.UtcNow;
            TotalReadingTimeMinutes = 0;
            IsCompleted = false;
        }

        // 📖 Progress Methods
        public void UpdateProgress(int currentPage, int readingTimeMinutes)
        {
            if (currentPage < 1 || currentPage > TotalPages)
                throw new ArgumentException("Invalid page number", nameof(currentPage));

            if (readingTimeMinutes < 0)
                throw new ArgumentException("Reading time cannot be negative", nameof(readingTimeMinutes));

            CurrentPage = currentPage;
            TotalReadingTimeMinutes += readingTimeMinutes;
            LastReadAt = DateTime.UtcNow;

            // Check if completed
            if (currentPage == TotalPages)
            {
                IsCompleted = true;
            }
        }

        public void MarkAsCompleted()
        {
            IsCompleted = true;
            CurrentPage = TotalPages;
        }

        public int GetProgressPercentage()
        {
            return (int)((double)CurrentPage / TotalPages * 100);
        }
    }
}