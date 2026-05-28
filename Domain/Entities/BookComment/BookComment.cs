using System;
using System.Collections.Generic;

namespace Domain.Entities.BookComment
{
    public class BookComment
    {
        public int Id { get; private set; }
        public int BookId { get; private set; }
        public int ReaderProfileId { get; private set; }
        public string Body { get; private set; }
        public bool IsSpoiler { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }

        // Navigation properties
        public Book.Book Book { get; private set; } = default!;
        public ReaderProfile.ReaderProfile ReaderProfile { get; private set; } = default!;
        public ICollection<CommentVote> Votes { get; private set; } = new List<CommentVote>();

        private BookComment() { } // EF Core

        public BookComment(int bookId, int readerProfileId, string body, bool isSpoiler = false)
        {
            if (string.IsNullOrWhiteSpace(body))
                throw new ArgumentException("Comment body cannot be empty.", nameof(body));

            BookId = bookId;
            ReaderProfileId = readerProfileId;
            Body = body;
            IsSpoiler = isSpoiler;
            CreatedAt = DateTime.UtcNow;
        }

        public void UpdateBody(string newBody)
        {
            if (string.IsNullOrWhiteSpace(newBody))
                throw new ArgumentException("Comment body cannot be empty.", nameof(newBody));

            Body = newBody;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
