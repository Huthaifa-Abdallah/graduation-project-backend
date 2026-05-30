using Application.Abstractions;
using Application.Book.Common;
using Application.Library.Common;
using Application.Exceptions;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Library.GetMyLibrary
{
    public class GetMyLibraryHandler
    {
        private readonly IUserFavoriteBookRepository _favRepo;
        private readonly IReaderProfileRepository _readerRepo;

        public GetMyLibraryHandler(
            IUserFavoriteBookRepository favRepo,
            IReaderProfileRepository readerRepo)
        {
            _favRepo = favRepo;
            _readerRepo = readerRepo;
        }

        public async Task<PagedResponse<LibraryBookResponse>> Handle(GetMyLibraryRequest request, CancellationToken ct)
        {
            // 1. Find the reader profile
            var reader = await _readerRepo.GetByUserIdAsync(request.UserId, ct);
            if (reader is null)
                throw new NotFoundException("Reader profile not found.");

            // 2. Pagination defaults
            var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
            var pageSize = request.PageSize > 0 ? request.PageSize : 10;
            if (pageSize > 100) pageSize = 100;

            // 3. Get paged favorites
            var (items, totalCount) = await _favRepo.GetLibraryAsync(reader.Id, request.Status, pageNumber, pageSize, ct);

            var responses = items.Select(f => new LibraryBookResponse(
                BookId: f.BookId,
                Title: f.Book.Title,
                AuthorName: f.Book.AuthorId.HasValue && f.Book.Author?.User is not null ? $"{f.Book.Author.User.FirstName} {f.Book.Author.User.LastName}" : (f.Book.ExternalAuthorName ?? "Unknown"),
                CategoryName: f.Book.Category.Name,
                TotalPages: f.Book.TotalPages,
                CoverImageUrl: f.Book.CoverImageUrl,
                EpubFileUrl: f.Book.EpubFileUrl,
                ViewCount: f.Book.ViewCount,
                AddedAt: f.AddedAt,
                Status: f.Status
            )).ToList();

            return new PagedResponse<LibraryBookResponse>(responses, totalCount, pageNumber, pageSize);
        }
    }
}
