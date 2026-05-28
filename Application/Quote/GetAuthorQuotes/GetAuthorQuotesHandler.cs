using Application.Abstractions;
using Application.Book.Common;
using Application.Quote.GetQuotes;
using Domain.Entities.BookComment;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Quote.GetAuthorQuotes
{
    public class GetAuthorQuotesHandler
    {
        private readonly IQuoteRepository _quoteRepo;

        public GetAuthorQuotesHandler(IQuoteRepository quoteRepo)
        {
            _quoteRepo = quoteRepo;
        }

        public async Task<PagedResponse<QuoteDetailsResponse>> Handle(GetAuthorQuotesRequest request, CancellationToken ct)
        {
            var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
            var pageSize = request.PageSize > 0 ? request.PageSize : 10;
            if (pageSize > 100) pageSize = 100;

            var (items, totalCount) = await _quoteRepo.GetPagedAuthorQuotesAsync(
                request.AuthorId,
                pageNumber,
                pageSize,
                ct);

            var responses = items.Select(q => {
                var upvotes = q.Votes.Count(v => v.VoteType == VoteType.Upvote);
                var downvotes = q.Votes.Count(v => v.VoteType == VoteType.Downvote);
                
                return new QuoteDetailsResponse(
                    q.Id,
                    q.BookId,
                    q.Book.Title,
                    q.Book.CategoryId,
                    q.Book.Category?.Name ?? "Unknown Category",
                    q.ReaderProfileId,
                    q.ReaderProfile?.UserId ?? 0,
                    q.ReaderProfile?.User != null ? $"{q.ReaderProfile.User.FirstName} {q.ReaderProfile.User.LastName}" : "Unknown Reader",
                    q.Content,
                    q.PageNumber,
                    q.IsPublic,
                    q.CreatedAt,
                    upvotes,
                    downvotes,
                    null
                );
            }).ToList();

            return new PagedResponse<QuoteDetailsResponse>(responses, totalCount, pageNumber, pageSize);
        }
    }
}
