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

        public async Task<List<BookListResponse>> Handle(bool includeUnpublished, CancellationToken ct)
        {
            var books = await _repo.GetAllAsync(includeUnpublished, ct);

            return books.Select(b => new BookListResponse(
                b.Id,
                b.Title,
                $"{b.Author.User.FirstName} {b.Author.User.LastName}",
                b.Category.Name,
                b.TotalPages,
                b.CoverImageUrl,
                b.IsPublished,
                b.ViewCount
            )).ToList();
        }
    }
}