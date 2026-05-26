using System;

namespace Domain.Entities.BookPurchase
{
    public enum PurchaseType : byte
    {
        USD = 0,
        Tokens = 1
    }

    public class BookPurchase
    {
        public int Id { get; private set; }
        public int ReaderProfileId { get; private set; }
        public int BookId { get; private set; }
        public decimal Price { get; private set; }
        public int TokensSpent { get; private set; }
        public PurchaseType PurchaseType { get; private set; }
        public DateTime PurchasedAt { get; private set; }

        // Navigation properties
        public ReaderProfile.ReaderProfile ReaderProfile { get; private set; } = default!;
        public Book.Book Book { get; private set; } = default!;

        // EF Constructor
        private BookPurchase() { }

        public BookPurchase(int readerProfileId, int bookId, decimal price, int tokensSpent, PurchaseType purchaseType)
        {
            if (price < 0)
                throw new ArgumentException("Price cannot be negative.", nameof(price));

            if (tokensSpent < 0)
                throw new ArgumentException("Tokens spent cannot be negative.", nameof(tokensSpent));

            ReaderProfileId = readerProfileId;
            BookId = bookId;
            Price = price;
            TokensSpent = tokensSpent;
            PurchaseType = purchaseType;
            PurchasedAt = DateTime.UtcNow;
        }
    }
}
