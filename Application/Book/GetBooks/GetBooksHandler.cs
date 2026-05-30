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

        public GetBooksHandler(IBookRepository repo, IDiscountRepository discountRepo, IAppSettingRepository settingRepo)
        {
            _repo = repo;
            _discountRepo = discountRepo;
            _settingRepo = settingRepo;
        }

        public async Task<PagedResponse<BookListResponse>> Handle(GetBooksRequest request, CancellationToken ct)
        {
            var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
            var pageSize = request.PageSize > 0 ? request.PageSize : 10;
            if (pageSize > 100) pageSize = 100;

            var (items, totalCount) = await _repo.GetPagedBooksAsync(request.CategoryId, request.IncludeUnpublished, pageNumber, pageSize, ct);

            var setting = await _settingRepo.GetByKeyAsync(AppSettingKeys.TokensPerUSD, ct);
            var tokensPerUSD = decimal.TryParse(setting?.Value, out var rate) ? rate : 10m;

            var bookResponses = new List<BookListResponse>();
            foreach (var b in items)
            {
                var priceTokens = b.Price * tokensPerUSD;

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
                    priceTokens
                ));
            }

            return new PagedResponse<BookListResponse>(bookResponses, totalCount, pageNumber, pageSize);
        }
    }
}