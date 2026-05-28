using Application.Abstractions;
using Application.BookComment.Common;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.BookComment.SubmitComment
{
    public class SubmitCommentHandler
    {
        private readonly IBookCommentRepository _commentRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBookRepository _bookRepo;
        private readonly IReaderProfileRepository _readerRepo;

        public SubmitCommentHandler(
            IBookCommentRepository commentRepo,
            IBookRepository bookRepo,
            IReaderProfileRepository readerRepo,
            IUnitOfWork unitOfWork)
        {
            _commentRepo = commentRepo;
            _bookRepo = bookRepo;
            _readerRepo = readerRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<CommentResponse> Handle(SubmitCommentRequest request, CancellationToken ct)
        {
            var reader = await _readerRepo.GetByUserIdAsync(request.UserId, ct);
            if (reader == null)
                throw new NotFoundException("Reader profile not found.");

            var book = await _bookRepo.GetByIdAsync(request.BookId, ct);
            if (book == null || !book.IsPublished)
                throw new NotFoundException("Book not found or not published.");

            var comment = new Domain.Entities.BookComment.BookComment(request.BookId, reader.Id, request.Body, request.IsSpoiler);
            await _commentRepo.AddAsync(comment, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            var readerName = reader.User != null ? $"{reader.User.FirstName} {reader.User.LastName}" : "Unknown Reader";
            return new CommentResponse(
                comment.Id,
                comment.BookId,
                comment.ReaderProfileId,
                reader.UserId,
                readerName,
                comment.Body,
                comment.IsSpoiler,
                comment.CreatedAt,
                comment.UpdatedAt,
                0,
                0,
                null
            );
        }
    }
}
