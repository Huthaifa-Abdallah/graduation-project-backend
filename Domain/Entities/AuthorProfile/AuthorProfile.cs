using System;
using System.Collections.Generic;
using Domain.Entities.UserEntity;

namespace Domain.Entities.AuthorProfile
{
    public class AuthorProfile
    {
        public int Id { get; private set; }
        public int UserId { get; private set; }

        // Author Info
        public string Bio { get; private set; } = string.Empty;
        public string? Website { get; private set; }

        // Approval Status
        public bool IsApproved { get; private set; }
        public DateTime? ApprovedAt { get; private set; }
        public int? ApprovedByAdminId { get; private set; }

        // Stats
        public int TotalBooksPublished { get; private set; }
        public int TotalBooksSubmitted { get; private set; }

        public DateTime CreatedAt { get; private set; }

        // 🔧 Navigation Properties
        public User User { get; private set; } = default!;
        public User? ApprovedByAdmin { get; private set; }
        public ICollection<Book.Book> Books { get; private set; } = new List<Book.Book>();
        public ICollection<PublisherRequest.PublisherRequest> PublisherRequests { get; private set; } = new List<PublisherRequest.PublisherRequest>();

        // EF Constructor
        private AuthorProfile() { }

        public AuthorProfile(int userId, string bio, string? website = null)
        {
            UserId = userId;
            Bio = bio ?? throw new ArgumentNullException(nameof(bio));
            Website = website;
            IsApproved = false;
            TotalBooksPublished = 0;
            TotalBooksSubmitted = 0;
            CreatedAt = DateTime.UtcNow;
        }

        // ✅ Approval Methods
        public void Approve(int adminId)
        {
            if (IsApproved)
                throw new InvalidOperationException("Author is already approved");

            IsApproved = true;
            ApprovedAt = DateTime.UtcNow;
            ApprovedByAdminId = adminId;
        }

        public void Reject()
        {
            IsApproved = false;
            ApprovedAt = null;
            ApprovedByAdminId = null;
        }

        // 📝 Update Bio
        public void UpdateBio(string bio, string? website)
        {
            if (string.IsNullOrWhiteSpace(bio))
                throw new ArgumentException("Bio cannot be empty", nameof(bio));

            Bio = bio;
            Website = website;
        }

        // 📚 Book Stats
        public void IncrementBooksPublished()
        {
            TotalBooksPublished++;
        }

        public void IncrementBooksSubmitted()
        {
            TotalBooksSubmitted++;
        }

        public void DecrementBooksPublished()
        {
            if (TotalBooksPublished > 0)
                TotalBooksPublished--;
        }

        public void DecrementBooksSubmitted()
        {
            if (TotalBooksSubmitted > 0)
                TotalBooksSubmitted--;
        }
    }
}