using System;
using System.Collections.Generic;

namespace Domain.Entities.Discount
{
    public enum DiscountType : byte
    {
        GeneralDiscount = 0,
        TokenBasedDiscount = 1
    }

    public enum DiscountStatus : byte
    {
        Pending = 0,
        Rejected = 1,
        Approved = 2,
        Active = 3,
        Expired = 4
    }

    public class Discount
    {
        public int Id { get; private set; }
        public int BookId { get; private set; }
        public int AuthorProfileId { get; private set; }

        // Discount Configuration
        public DiscountType Type { get; private set; }
        public decimal Percentage { get; private set; }
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }

        // Token-Based Discount Only
        public int? RequiredTokenAmount { get; private set; }

        // Lifecycle
        public DiscountStatus Status { get; private set; }
        public int? ReviewedByAdminId { get; private set; }
        public string? AdminNotes { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? ReviewedAt { get; private set; }

        // 🔧 Navigation Properties
        public Book.Book Book { get; private set; } = default!;
        public AuthorProfile.AuthorProfile AuthorProfile { get; private set; } = default!;
        public UserEntity.User? ReviewedByAdmin { get; private set; }
        public ICollection<DiscountUsage> Usages { get; private set; } = new List<DiscountUsage>();

        // EF Constructor
        private Discount() { }

        public Discount(
            int bookId,
            int authorProfileId,
            DiscountType type,
            decimal percentage,
            DateTime startDate,
            DateTime endDate,
            int? requiredTokenAmount = null)
        {
            if (percentage < 1 || percentage > 99)
                throw new ArgumentException("Discount percentage must be between 1 and 99.", nameof(percentage));
            if (endDate <= startDate)
                throw new ArgumentException("End date must be strictly after start date.", nameof(endDate));
            if (startDate < DateTime.UtcNow.Date)
                throw new ArgumentException("Start date cannot be in the past.", nameof(startDate));
            if (type == DiscountType.TokenBasedDiscount && (requiredTokenAmount == null || requiredTokenAmount <= 0))
                throw new ArgumentException("Required token amount must be a positive integer for token-based discounts.", nameof(requiredTokenAmount));

            BookId = bookId;
            AuthorProfileId = authorProfileId;
            Type = type;
            Percentage = percentage;
            StartDate = startDate;
            EndDate = endDate;
            RequiredTokenAmount = type == DiscountType.TokenBasedDiscount ? requiredTokenAmount : null;
            Status = DiscountStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        // --- Lifecycle Transitions ---

        public void Approve(int adminId, string? notes = null)
        {
            if (Status != DiscountStatus.Pending)
                throw new InvalidOperationException("Only pending discounts can be approved.");

            Status = DiscountStatus.Approved;
            ReviewedByAdminId = adminId;
            AdminNotes = notes;
            ReviewedAt = DateTime.UtcNow;
        }

        public void Reject(int adminId, string? notes = null)
        {
            if (Status != DiscountStatus.Pending)
                throw new InvalidOperationException("Only pending discounts can be rejected.");

            Status = DiscountStatus.Rejected;
            ReviewedByAdminId = adminId;
            AdminNotes = notes;
            ReviewedAt = DateTime.UtcNow;
        }

        public void Activate()
        {
            if (Status != DiscountStatus.Approved)
                throw new InvalidOperationException("Only approved discounts can be activated.");

            Status = DiscountStatus.Active;
        }

        public void Expire()
        {
            if (Status != DiscountStatus.Active)
                throw new InvalidOperationException("Only active discounts can be expired.");

            Status = DiscountStatus.Expired;
        }

        // --- Price Calculation (BR-12) ---

        public decimal CalculateEffectivePrice(decimal originalPrice)
        {
            return originalPrice * (1 - Percentage / 100m);
        }

        // --- Status Helpers ---

        public bool IsBlockingNewDiscount()
        {
            // BR-01: Only one discount per book except Rejected and Expired
            return Status != DiscountStatus.Rejected && Status != DiscountStatus.Expired;
        }
    }
}
