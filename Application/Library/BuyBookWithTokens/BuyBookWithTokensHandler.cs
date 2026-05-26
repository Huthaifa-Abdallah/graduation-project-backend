using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.Discount;
using Domain.Entities.Notification;
using Domain.Entities.UserFavoriteBook;
using System;
using System.Threading;
using System.Threading.Tasks;

using FavoriteEntity = Domain.Entities.UserFavoriteBook.UserFavoriteBook;
using NotificationEntity = Domain.Entities.Notification.Notification;

namespace Application.Library.BuyBookWithTokens
{
    public class BuyBookWithTokensHandler
    {
        private readonly IUserFavoriteBookRepository _favRepo;
        private readonly IBookRepository _bookRepo;
        private readonly IReaderProfileRepository _readerRepo;
        private readonly IAppSettingRepository _settingRepo;
        private readonly ITokenTransactionRepository _tokenTxRepo;
        private readonly INotificationRepository _notificationRepo;
        private readonly IBookPurchaseRepository _purchaseRepo;
        private readonly IUnitOfWork _unitOfWork;

        public BuyBookWithTokensHandler(
            IUserFavoriteBookRepository favRepo,
            IBookRepository bookRepo,
            IReaderProfileRepository readerRepo,
            IAppSettingRepository settingRepo,
            ITokenTransactionRepository tokenTxRepo,
            INotificationRepository notificationRepo,
            IBookPurchaseRepository purchaseRepo,
            IUnitOfWork unitOfWork)
        {
            _favRepo = favRepo;
            _bookRepo = bookRepo;
            _readerRepo = readerRepo;
            _settingRepo = settingRepo;
            _tokenTxRepo = tokenTxRepo;
            _notificationRepo = notificationRepo;
            _purchaseRepo = purchaseRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(BuyBookWithTokensRequest request, CancellationToken ct)
        {
            // 1. Find the reader profile for this user
            var reader = await _readerRepo.GetByUserIdAsync(request.UserId, ct);
            if (reader is null)
                throw new NotFoundException("Reader profile not found.");

            // 2. Verify book exists and is published
            var book = await _bookRepo.GetByIdAsync(request.BookId, ct);
            if (book is null || !book.IsPublished)
                throw new NotFoundException("Book not found or not published.");

            // 3. Verify user doesn't already own the book
            var existing = await _favRepo.GetAsync(reader.Id, request.BookId, ct);
            if (existing is not null)
                throw new ConflictException("You already own this book or it is already in your wishlist.");

            // 4. Calculate token price
            var setting = await _settingRepo.GetByKeyAsync(AppSettingKeys.TokensPerUSD, ct);
            var tokensPerUSD = decimal.TryParse(setting?.Value, out var rate) ? rate : 10m;
            var requiredTokens = (int)Math.Round(book.Price * tokensPerUSD);

            // 5. Verify token balance
            if (reader.TokenBalance < requiredTokens)
                throw new InvalidOperationException($"Insufficient tokens. You need {requiredTokens} tokens but have {reader.TokenBalance}.");

            // 6. Spend tokens
            if (requiredTokens > 0)
            {
                reader.SpendTokens(requiredTokens);

                // 7. Log token transaction
                var tokenTx = new TokenTransaction(request.UserId, requiredTokens, TokenTransactionType.Deducted, null);
                await _tokenTxRepo.AddAsync(tokenTx, ct);

                // 8. Notify user
                var notification = new NotificationEntity(
                    request.UserId,
                    NotificationType.TokensDeducted,
                    "Tokens Deducted",
                    $"{requiredTokens} tokens have been deducted from your wallet to purchase the book: {book.Title}."
                );
                await _notificationRepo.AddAsync(notification, ct);
            }

            // 9. Add book to library
            var favorite = new FavoriteEntity(reader.Id, request.BookId, ReadingStatus.WantToRead);
            await _favRepo.AddAsync(favorite, ct);

            // Log purchase transaction
            var purchase = new Domain.Entities.BookPurchase.BookPurchase(
                reader.Id,
                request.BookId,
                book.Price,
                requiredTokens,
                Domain.Entities.BookPurchase.PurchaseType.Tokens
            );
            await _purchaseRepo.AddAsync(purchase, ct);

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
