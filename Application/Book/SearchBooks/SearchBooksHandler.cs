using Application.Abstractions;
using Application.Book.Common;
using Application.Exceptions;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Book.SearchBooks
{
    public class SearchBooksHandler
    {
        private readonly IBookRepository _repo;
        private readonly IDiscountRepository _discountRepo;
        private readonly IAppSettingRepository _settingRepo;

        public SearchBooksHandler(IBookRepository repo, IDiscountRepository discountRepo, IAppSettingRepository settingRepo)
        {
            _repo = repo;
            _discountRepo = discountRepo;
            _settingRepo = settingRepo;
        }

        public async Task<PagedResponse<BookListResponse>> Handle(
            SearchBooksRequest request,
            CancellationToken ct)
        {
            var term = (request.SearchTerm ?? string.Empty).Trim();

            if (!string.IsNullOrEmpty(term) && term.Length < 2)
                throw new ValidationException(
                    "Search term must be at least 2 characters when provided.");

            var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
            var pageSize   = request.PageSize   > 0 ? request.PageSize   : 10;
            if (pageSize > 100) pageSize = 100;

            var (items, totalCount) = await _repo.SearchBooksAsync(
                term, 
                request.CategoryId, 
                request.LanguageId, 
                request.MinimumRating, 
                pageNumber, 
                pageSize, 
                ct);

            var setting = await _settingRepo.GetByKeyAsync(AppSettingKeys.TokensPerUSD, ct);
            var tokensPerUSD = decimal.TryParse(setting?.Value, out var rate) ? rate : 10m;

            var bookResponses = new List<BookListResponse>();
            foreach (var b in items)
            {
                var priceTokens = b.Price * tokensPerUSD;

                bookResponses.Add(new BookListResponse(
                    b.Id,
                    b.Title,
                    $"{b.Author.User.FirstName} {b.Author.User.LastName}",
                    b.Category.Name,
                    b.TotalPages,
                    b.CoverImageUrl,
                    b.IsPublished,
                    b.ViewCount,
                    b.Price,
                    priceTokens
                ));
            }

            return new PagedResponse<BookListResponse>(bookResponses, totalCount, pageNumber, pageSize);
        }
    }
}
