using Application.Abstractions;
using Application.Exceptions;
using System;
using System.Threading;
using System.Threading.Tasks;

using FavoriteEntity = Domain.Entities.UserFavoriteBook.UserFavoriteBook;

namespace Application.Library.AddToLibrary
{
    public class AddToLibraryHandler
    {
        private readonly IUserFavoriteBookRepository _favRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBookRepository _bookRepo;
        private readonly IReaderProfileRepository _readerRepo;

        public AddToLibraryHandler(
            IUserFavoriteBookRepository favRepo,
            IBookRepository bookRepo,
            IReaderProfileRepository readerRepo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _favRepo = favRepo;
            _bookRepo = bookRepo;
            _readerRepo = readerRepo;
        }

        public async Task Handle(AddToLibraryRequest request, CancellationToken ct)
        {
            // 1. Find the reader profile for this user
            var reader = await _readerRepo.GetByUserIdAsync(request.UserId, ct);
            if (reader is null)
                throw new NotFoundException("Reader profile not found.");

            // 2. Verify book exists and is published
            var book = await _bookRepo.GetByIdAsync(request.BookId, ct);
            if (book is null || !book.IsPublished)
                throw new NotFoundException("Book not found or not published.");

            // 3. Update or Create
            var existing = await _favRepo.GetAsync(reader.Id, request.BookId, ct);
            if (existing is not null)
            {
                existing.UpdateStatus(request.Status);
                // The entity is tracked by EF, so changes will be saved
            }
            else
            {
                // If the book is not free, the user must have purchased it first (which would have created a record)
                if (book.Price > 0)
                {
                    throw new ValidationException("This book is not free. You must purchase it first.");
                }

                var favorite = new FavoriteEntity(reader.Id, request.BookId, request.Status);
                await _favRepo.AddAsync(favorite, ct);
            }

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
