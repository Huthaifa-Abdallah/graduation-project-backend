using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using Application.Book.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Discount;


namespace Application.Book.GetBooks
{
    public class GetBooksHandler
    {
        private readonly IBookRepository _repo;
        private readonly IDiscountRepository _discountRepo;
        private readonly IAppSettingRepository _settingRepo;
        private readonly IUserFavoriteBookRepository _favRepo;
        private readonly IReaderProfileRepository _readerRepo;

        public GetBooksHandler(
            IBookRepository repo, 
            IDiscountRepository discountRepo, 
            IAppSettingRepository settingRepo,
            IUserFavoriteBookRepository favRepo,
            IReaderProfileRepository readerRepo)
        {
            _repo = repo;
            _discountRepo = discountRepo;
            _settingRepo = settingRepo;
            _favRepo = favRepo;
            _readerRepo = readerRepo;
        }

        public async Task<PagedResponse<BookListResponse>> Handle(GetBooksRequest request, int? currentUserId, CancellationToken ct)
        {
            var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
            var pageSize = request.PageSize > 0 ? request.PageSize : 10;
            if (pageSize > 100) pageSize = 100;

            var (items, totalCount) = await _repo.GetPagedBooksAsync(request.CategoryId, request.IncludeUnpublished, pageNumber, pageSize, ct);

            var setting = await _settingRepo.GetByKeyAsync(AppSettingKeys.TokensPerUSD, ct);
            var tokensPerUSD = decimal.TryParse(setting?.Value, out var rate) ? rate : 10m;

            var libraryStatuses = new Dictionary<int, Domain.Entities.UserFavoriteBook.ReadingStatus>();
            if (currentUserId.HasValue)
            {
                var reader = await _readerRepo.GetByUserIdAsync(currentUserId.Value, ct);
                if (reader != null)
                {
                    var bookIds = items.Select(b => b.Id).ToList();
                    libraryStatuses = await _favRepo.GetStatusesForBooksAsync(reader.Id, bookIds, ct);
                }
            }

            var bookResponses = new List<BookListResponse>();
            foreach (var b in items)
            {
                var priceTokens = b.Price * tokensPerUSD;
                libraryStatuses.TryGetValue(b.Id, out var status);
                Domain.Entities.UserFavoriteBook.ReadingStatus? libraryStatus = libraryStatuses.ContainsKey(b.Id) ? status : null;

                bookResponses.Add(new BookListResponse(
                    b.Id,
                    b.Title,
                    b.AuthorId.HasValue && b.Author?.User is not null ? $"{b.Author.User.FirstName} {b.Author.User.LastName}" : (b.ExternalAuthorName ?? "Unknown"),
                    b.Category.Name,
                    b.TotalPages,
                    b.CoverImageUrl,
                    b.IsPublished,
                    b.ViewCount,
                    b.Price,
                    priceTokens,
                    libraryStatus
                ));
            }

            return new PagedResponse<BookListResponse>(bookResponses, totalCount, pageNumber, pageSize);
        }
    }
}