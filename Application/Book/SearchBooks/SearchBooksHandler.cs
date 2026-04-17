using Application.Abstractions;
using Application.Book.Common;
using Application.Exceptions;

namespace Application.Book.SearchBooks
{
    public class SearchBooksHandler
    {
        private readonly IBookRepository _repo;

        public SearchBooksHandler(IBookRepository repo)
        {
            _repo = repo;
        }

        public async Task<PagedResponse<BookListResponse>> Handle(
            SearchBooksRequest request,
            CancellationToken ct)
        {
            // ── Input normalisation & guard-rails ────────────────────────────
            var term = (request.SearchTerm ?? string.Empty).Trim();

            if (!string.IsNullOrEmpty(term) && term.Length < 2)
                throw new ValidationException(
                    "Search term must be at least 2 characters when provided.");

            var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
            var pageSize   = request.PageSize   > 0 ? request.PageSize   : 10;
            if (pageSize > 100) pageSize = 100;

            // ── Delegate to the repository (single SQL round-trip) ───────────
            var (items, totalCount) = await _repo.SearchBooksAsync(
                term, 
                request.CategoryId, 
                request.LanguageId, 
                request.MinimumRating, 
                pageNumber, 
                pageSize, 
                ct);

            // ── Project domain entities → response DTOs ──────────────────────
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
