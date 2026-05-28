using Application.Abstractions;
using Application.Book.Common;
using Application.BookComment.Common;
using Application.Exceptions;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.BookComment.GetBookComments
{
    public class GetBookCommentsHandler
    {
        private readonly IBookCommentRepository _commentRepo;
        private readonly ICommentVoteRepository _voteRepo;
        private readonly IBookRepository _bookRepo;
        private readonly IReaderProfileRepository _readerRepo;

        public GetBookCommentsHandler(
            IBookCommentRepository commentRepo,
            ICommentVoteRepository voteRepo,
            IBookRepository bookRepo,
            IReaderProfileRepository readerRepo)
        {
            _commentRepo = commentRepo;
            _voteRepo = voteRepo;
            _bookRepo = bookRepo;
            _readerRepo = readerRepo;
        }

        public async Task<PagedResponse<CommentResponse>> Handle(GetBookCommentsRequest request, CancellationToken ct)
        {
            var book = await _bookRepo.GetByIdAsync(request.BookId, ct);
            if (book == null || !book.IsPublished)
                throw new NotFoundException("Book not found or not published.");

            var comments = await _commentRepo.GetByBookIdAsync(request.BookId, request.PageNumber, request.PageSize, ct);
            var totalCount = await _commentRepo.GetTotalCountByBookIdAsync(request.BookId, ct);

            int? currentReaderProfileId = null;
            if (request.CurrentUserId.HasValue)
            {
                var readerProfile = await _readerRepo.GetByUserIdAsync(request.CurrentUserId.Value, ct);
                currentReaderProfileId = readerProfile?.Id;
            }

            var mappedComments = new List<CommentResponse>();

            foreach (var c in comments)
            {
                int upvotes = await _voteRepo.GetUpvoteCountAsync(c.Id, ct);
                int downvotes = await _voteRepo.GetDownvoteCountAsync(c.Id, ct);
                
                byte? currentUserVote = null;
                if (currentReaderProfileId.HasValue)
                {
                    var vote = await _voteRepo.GetVoteAsync(c.Id, currentReaderProfileId.Value, ct);
                    if (vote != null)
                        currentUserVote = (byte)vote.VoteType;
                }

                mappedComments.Add(new CommentResponse(
                    c.Id,
                    c.BookId,
                    c.ReaderProfileId,
                    c.ReaderProfile?.UserId ?? 0,
                    c.ReaderProfile?.User != null ? $"{c.ReaderProfile.User.FirstName} {c.ReaderProfile.User.LastName}" : "Unknown Reader",
                    c.Body,
                    c.IsSpoiler,
                    c.CreatedAt,
                    c.UpdatedAt,
                    upvotes,
                    downvotes,
                    currentUserVote
                ));
            }

            return new PagedResponse<CommentResponse>(mappedComments, totalCount, request.PageNumber, request.PageSize);
        }
    }
}
