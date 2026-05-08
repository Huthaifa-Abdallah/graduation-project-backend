using System;

namespace Domain.Entities.Discount
{
    public enum TokenTransactionType : byte
    {
        Earned = 0,
        Deducted = 1,
        Refunded = 2
    }

    /// <summary>
    /// Audit log for all token operations per SRS Section 9.3.
    /// All token transactions must be logged with timestamp, user ID, discount ID, and type.
    /// </summary>
    public class TokenTransaction
    {
        public int Id { get; private set; }
        public int UserId { get; private set; }
        public int Amount { get; private set; }
        public TokenTransactionType Type { get; private set; }
        public int? DiscountId { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // 🔧 Navigation Properties
        public UserEntity.User User { get; private set; } = default!;
        public Discount? Discount { get; private set; }

        // EF Constructor
        private TokenTransaction() { }

        public TokenTransaction(int userId, int amount, TokenTransactionType type, int? discountId = null)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be positive.", nameof(amount));

            UserId = userId;
            Amount = amount;
            Type = type;
            DiscountId = discountId;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
