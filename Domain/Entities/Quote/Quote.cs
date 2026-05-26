using System;
using System.Collections.Generic;

namespace Domain.Entities.Quote
{
    public class Quote
    {
        public int Id { get; private set; }
        public int ReaderProfileId { get; private set; }
        public int BookId { get; private set; }

        public string Content { get; private set; } = default!;
        public int PageNumber { get; private set; }
        public bool IsPublic { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // 🔧 Navigation Properties
        public ReaderProfile.ReaderProfile ReaderProfile { get; private set; } = default!;
        public Book.Book Book { get; private set; } = default!;
        public ICollection<QuoteVote> Votes { get; private set; } = new List<QuoteVote>();

        // EF Constructor
        private Quote() { }

        public Quote(int readerProfileId, int bookId, string content, int pageNumber, bool isPublic = true)
        {
            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Quote content is required", nameof(content));

            if (pageNumber <= 0)
                throw new ArgumentException("Page number must be positive", nameof(pageNumber));

            ReaderProfileId = readerProfileId;
            BookId = bookId;
            Content = content;
            PageNumber = pageNumber;
            IsPublic = isPublic;
            CreatedAt = DateTime.UtcNow;
        }

        public void MakePublic()
        {
            IsPublic = true;
        }

        public void MakePrivate()
        {
            IsPublic = false;
        }
    }
}