using System;

namespace Domain.Entities.Discount
{
    /// <summary>
    /// Tracks per-user usage of token-based discounts.
    /// Implements BR-07 (one-time use enforcement) and BR-06 (token refund on cancel).
    /// </summary>
    public class DiscountUsage
    {
        public int Id { get; private set; }
        public int DiscountId { get; private set; }
        public int UserId { get; private set; }
        public int TokensSpent { get; private set; }
        public bool IsCompleted { get; private set; }
        public DateTime AppliedAt { get; private set; }
        public DateTime? CompletedAt { get; private set; }
        public DateTime? RefundedAt { get; private set; }

        // 🔧 Navigation Properties
        public Discount Discount { get; private set; } = default!;
        public UserEntity.User User { get; private set; } = default!;

        // EF Constructor
        private DiscountUsage() { }

        public DiscountUsage(int discountId, int userId, int tokensSpent)
        {
            if (tokensSpent <= 0)
                throw new ArgumentException("Tokens spent must be positive.", nameof(tokensSpent));

            DiscountId = discountId;
            UserId = userId;
            TokensSpent = tokensSpent;
            IsCompleted = false;
            AppliedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Mark the discount usage as completed (purchase finalized).
        /// Tokens are NOT refunded after this point.
        /// </summary>
        public void MarkCompleted()
        {
            if (IsCompleted)
                throw new InvalidOperationException("Usage is already completed.");
            if (RefundedAt.HasValue)
                throw new InvalidOperationException("Cannot complete a refunded usage.");

            IsCompleted = true;
            CompletedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Mark the discount usage as refunded (user cancelled checkout).
        /// </summary>
        public void MarkRefunded()
        {
            if (IsCompleted)
                throw new InvalidOperationException("Cannot refund a completed purchase.");
            if (RefundedAt.HasValue)
                throw new InvalidOperationException("Usage is already refunded.");

            RefundedAt = DateTime.UtcNow;
        }
    }
}
