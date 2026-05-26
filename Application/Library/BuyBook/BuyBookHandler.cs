using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.UserFavoriteBook;
using System;
using System.Threading;
using System.Threading.Tasks;

using FavoriteEntity = Domain.Entities.UserFavoriteBook.UserFavoriteBook;

namespace Application.Library.BuyBook
{
    public class BuyBookHandler
    {
        private readonly IUserFavoriteBookRepository _favRepo;
        private readonly IBookRepository _bookRepo;
        private readonly IReaderProfileRepository _readerRepo;
        private readonly IBookPurchaseRepository _purchaseRepo;
        private readonly IUnitOfWork _unitOfWork;

        public BuyBookHandler(
            IUserFavoriteBookRepository favRepo,
            IBookRepository bookRepo,
            IReaderProfileRepository readerRepo,
            IBookPurchaseRepository purchaseRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _favRepo = favRepo;
            _bookRepo = bookRepo;
            _readerRepo = readerRepo;
            _purchaseRepo = purchaseRepo;
        }

        public async Task Handle(BuyBookRequest request, CancellationToken ct)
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
            {
                throw new ConflictException("You already own this book or it is already in your wishlist.");
            }

            // 4. Since payment is simulated (graduation project requirement),
            // we simply add the book to the user's wishlist (UserFavoriteBooks)
            var favorite = new FavoriteEntity(reader.Id, request.BookId, ReadingStatus.WantToRead);
            await _favRepo.AddAsync(favorite, ct);

            // Log purchase transaction
            var purchase = new Domain.Entities.BookPurchase.BookPurchase(
                reader.Id,
                request.BookId,
                book.Price,
                0,
                Domain.Entities.BookPurchase.PurchaseType.USD
            );
            await _purchaseRepo.AddAsync(purchase, ct);

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
