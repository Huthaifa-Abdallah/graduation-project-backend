using System;

namespace Domain.Entities.UserFavoriteBook
{
    public class UserFavoriteBook
    {
        public int ReaderProfileId { get; private set; }
        public int BookId { get; private set; }
        public DateTime AddedAt { get; private set; }
        public ReadingStatus Status { get; private set; }

        // 🔧 Navigation Properties
        public ReaderProfile.ReaderProfile ReaderProfile { get; private set; } = default!;
        public Book.Book Book { get; private set; } = default!;

        // EF Constructor
        private UserFavoriteBook() { }

        public UserFavoriteBook(int readerProfileId, int bookId, ReadingStatus status = ReadingStatus.WantToRead)
        {
            ReaderProfileId = readerProfileId;
            BookId = bookId;
            AddedAt = DateTime.UtcNow;
            Status = status;
        }

        public void UpdateStatus(ReadingStatus newStatus)
        {
            Status = newStatus;
        }
    }
}