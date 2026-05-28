using Application.Abstractions;
using Application.Book.Common;
using Domain.Entities.BookComment;
using Domain.Entities.Quote;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Quote.GetQuotes
{
    public class GetQuotesHandler
    {
        private readonly IQuoteRepository _quoteRepo;

        public GetQuotesHandler(IQuoteRepository quoteRepo)
        {
            _quoteRepo = quoteRepo;
        }

        public async Task<PagedResponse<QuoteDetailsResponse>> Handle(GetQuotesRequest request, CancellationToken ct)
        {
            var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
            var pageSize = request.PageSize > 0 ? request.PageSize : 10;
            if (pageSize > 100) pageSize = 100;

            var (items, totalCount) = await _quoteRepo.GetPagedQuotesAsync(
                request.BookId,
                request.CategoryId,
                request.ReaderUserId,
                request.Date,
                request.SortBy,
                pageNumber,
                pageSize,
                ct);

            var responses = items.Select(q => {
                var upvotes = q.Votes.Count(v => v.VoteType == VoteType.Upvote);
                var downvotes = q.Votes.Count(v => v.VoteType == VoteType.Downvote);
                byte? currentUserVote = null;

                if (request.CurrentUserId.HasValue)
                {
                    var vote = q.Votes.FirstOrDefault(v => v.ReaderProfile?.UserId == request.CurrentUserId.Value);
                    if (vote != null)
                    {
                        currentUserVote = (byte)vote.VoteType;
                    }
                }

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
                    currentUserVote
                );
            }).ToList();

            return new PagedResponse<QuoteDetailsResponse>(responses, totalCount, pageNumber, pageSize);
        }
    }
}
