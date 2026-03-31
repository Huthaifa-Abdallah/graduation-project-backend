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


namespace Application.Book.GetBooks
{
    public class GetBooksHandler
    {
        private readonly IBookRepository _repo;

        public GetBooksHandler(IBookRepository repo)
        {
            _repo = repo;
        }

        public async Task<PagedResponse<BookListResponse>> Handle(GetBooksRequest request, CancellationToken ct)
        {
            var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
            var pageSize = request.PageSize > 0 ? request.PageSize : 10;
            if (pageSize > 100) pageSize = 100; // الحد الأقصى

            var (items, totalCount) = await _repo.GetPagedBooksAsync(request.CategoryId, request.IncludeUnpublished, pageNumber, pageSize, ct);

            var bookResponses = items.Select(b => new BookListResponse(
                b.Id,
                b.Title,
                $"{b.Author.User.FirstName} {b.Author.User.LastName}",
                b.Category.Name,
                b.TotalPages,
                b.CoverImageUrl,
                b.IsPublished,
                b.ViewCount
            )).ToList();

            return new PagedResponse<BookListResponse>(bookResponses, totalCount, pageNumber, pageSize);
        }
    }
}