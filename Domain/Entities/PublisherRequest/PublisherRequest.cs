using System;
using Domain.Entities.UserEntity;

namespace Domain.Entities.PublisherRequest
{
    public enum PublisherRequestStatus : byte
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }

    public enum RequestType : byte
    {
        NewBook = 0,
        ModifyBook = 1,
        RemoveBook = 2
    }

    public class PublisherRequest
    {
        public int Id { get; private set; }
        public int AuthorProfileId { get; private set; }
        public int? ReviewedByAdminId { get; private set; }

        public RequestType Type { get; private set; }
        public int? TargetBookId { get; private set; }

        public string RequestMessage { get; private set; } = default!;
        public PublisherRequestStatus Status { get; private set; }
        public string? AdminNotes { get; private set; }

        public DateTime CreatedAt { get; private set; }
        public DateTime? ReviewedAt { get; private set; }

        // ── New Book metadata (populated only for RequestType.NewBook) ──
        public string? BookTitle { get; private set; }
        public string? BookEpubFileUrl { get; private set; }
        public string? BookCoverImageUrl { get; private set; }
        public string? BookIsbn { get; private set; }
        public string? BookSummary { get; private set; }
        public int? BookCategoryId { get; private set; }
        public int? BookLanguageId { get; private set; }
        public decimal? BookPrice { get; private set; }
        public int? BookTotalPages { get; private set; }

        // 🔧 Navigation Properties
        public AuthorProfile.AuthorProfile AuthorProfile { get; private set; } = default!;
        public User? ReviewedByAdmin { get; private set; }

        // EF Constructor
        private PublisherRequest() { }

        // ── Constructor for NewBook requests ──
        public PublisherRequest(
            int authorProfileId,
            string bookTitle,
            string bookEpubFileUrl,
            string? bookCoverImageUrl,
            string bookIsbn,
            string bookSummary,
            int bookCategoryId,
            int? bookLanguageId,
            decimal bookPrice,
            int bookTotalPages,
            string requestMessage)
        {
            if (string.IsNullOrWhiteSpace(bookTitle))
                throw new ArgumentException("Book title is required", nameof(bookTitle));
            if (string.IsNullOrWhiteSpace(bookEpubFileUrl))
                throw new ArgumentException("EPUB file URL is required", nameof(bookEpubFileUrl));
            if (string.IsNullOrWhiteSpace(bookIsbn))
                throw new ArgumentException("ISBN is required", nameof(bookIsbn));
            if (string.IsNullOrWhiteSpace(bookSummary))
                throw new ArgumentException("Book summary is required", nameof(bookSummary));
            if (bookCategoryId <= 0)
                throw new ArgumentException("Category is required", nameof(bookCategoryId));
            if (bookTotalPages <= 0)
                throw new ArgumentException("Total pages must be positive", nameof(bookTotalPages));
            if (bookPrice < 0)
                throw new ArgumentException("Price cannot be negative", nameof(bookPrice));
            if (string.IsNullOrWhiteSpace(requestMessage))
                throw new ArgumentException("Request message is required", nameof(requestMessage));

            AuthorProfileId = authorProfileId;
            Type = RequestType.NewBook;
            BookTitle = bookTitle.Trim();
            BookEpubFileUrl = bookEpubFileUrl.Trim();
            BookCoverImageUrl = bookCoverImageUrl?.Trim();
            BookIsbn = bookIsbn.Trim();
            BookSummary = bookSummary.Trim();
            BookCategoryId = bookCategoryId;
            BookLanguageId = bookLanguageId;
            BookPrice = bookPrice;
            BookTotalPages = bookTotalPages;
            RequestMessage = requestMessage.Trim();
            Status = PublisherRequestStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        // ── Constructor for ModifyBook / RemoveBook ──
        public PublisherRequest(int authorProfileId, RequestType type, string requestMessage, int? targetBookId = null)
        {
            if (string.IsNullOrWhiteSpace(requestMessage))
                throw new ArgumentException("Request message is required", nameof(requestMessage));

            if ((type == RequestType.ModifyBook || type == RequestType.RemoveBook) && targetBookId == null)
                throw new ArgumentException("TargetBookId is required when modifying or removing a book", nameof(targetBookId));

            AuthorProfileId = authorProfileId;
            Type = type;
            TargetBookId = targetBookId;
            RequestMessage = requestMessage;
            Status = PublisherRequestStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        public void Approve(int adminId, string? notes = null)
        {
            if (Status != PublisherRequestStatus.Pending)
                throw new InvalidOperationException("Only pending requests can be approved");

            Status = PublisherRequestStatus.Approved;
            ReviewedByAdminId = adminId;
            AdminNotes = notes;
            ReviewedAt = DateTime.UtcNow;
        }

        public void Reject(int adminId, string notes)
        {
            if (Status != PublisherRequestStatus.Pending)
                throw new InvalidOperationException("Only pending requests can be rejected");

            if (string.IsNullOrWhiteSpace(notes))
                throw new ArgumentException("Feedback is mandatory when rejecting a request", nameof(notes));

            Status = PublisherRequestStatus.Rejected;
            ReviewedByAdminId = adminId;
            AdminNotes = notes;
            ReviewedAt = DateTime.UtcNow;
        }
    }
}