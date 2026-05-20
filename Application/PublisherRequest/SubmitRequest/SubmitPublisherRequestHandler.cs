using Application.Abstractions;
using Application.Exceptions;
using Application.PublisherRequest.Common;
using Domain.Entities.PublisherRequest;
using Domain.Entities.UserEntity;
using System.Threading;
using System.Threading.Tasks;

using PublisherRequestEntity = Domain.Entities.PublisherRequest.PublisherRequest;

namespace Application.PublisherRequest.SubmitRequest
{
    public class SubmitPublisherRequestHandler
    {
        private readonly IPublisherRequestRepository _repo;
        private readonly IUserRepository _userRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IUnitOfWork _unitOfWork;

        public SubmitPublisherRequestHandler(
            IPublisherRequestRepository repo,
            IUserRepository userRepo,
            ICategoryRepository categoryRepo,
            IUnitOfWork unitOfWork)
        {
            _repo = repo;
            _userRepo = userRepo;
            _categoryRepo = categoryRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<PublisherRequestResponse> Handle(int userId, SubmitPublisherRequestRequest request, CancellationToken ct)
        {
            // Validate the author
            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);
            if (user == null || user.Role != UserRole.Author || user.AuthorProfile == null)
                throw new NotFoundException("Author profile not found.");

            // Validate category exists
            var category = await _categoryRepo.GetByIdAsync(request.CategoryId, ct);
            if (category is null)
                throw new NotFoundException("Category", request.CategoryId);

            // Basic field validation
            if (string.IsNullOrWhiteSpace(request.Title))
                throw new ValidationException("Book title is required.");
            if (string.IsNullOrWhiteSpace(request.Isbn))
                throw new ValidationException("ISBN is required.");
            if (string.IsNullOrWhiteSpace(request.Summary))
                throw new ValidationException("Book summary is required.");
            if (string.IsNullOrWhiteSpace(request.EpubFileUrl))
                throw new ValidationException("EPUB file URL is required.");
            if (request.TotalPages <= 0)
                throw new ValidationException("Total pages must be positive.");
            if (request.Price < 0)
                throw new ValidationException("Price cannot be negative.");
            if (string.IsNullOrWhiteSpace(request.RequestMessage))
                throw new ValidationException("Request message is required.");

            var entity = new PublisherRequestEntity(
                authorProfileId: user.AuthorProfile.Id,
                bookTitle: request.Title.Trim(),
                bookEpubFileUrl: request.EpubFileUrl.Trim(),
                bookCoverImageUrl: request.CoverImageUrl?.Trim(),
                bookIsbn: request.Isbn.Trim(),
                bookSummary: request.Summary.Trim(),
                bookCategoryId: request.CategoryId,
                bookLanguageId: request.LanguageId,
                bookPrice: request.Price,
                bookTotalPages: request.TotalPages,
                requestMessage: request.RequestMessage.Trim()
            );

            await _repo.AddAsync(entity, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return new PublisherRequestResponse(
                entity.Id,
                entity.AuthorProfileId,
                $"{user.FirstName} {user.LastName}",
                entity.Type.ToString(),
                entity.RequestMessage,
                entity.Status,
                entity.AdminNotes,
                entity.ReviewedByAdminId,
                entity.CreatedAt,
                entity.ReviewedAt,
                entity.BookTitle,
                entity.BookEpubFileUrl,
                entity.BookCoverImageUrl,
                entity.BookIsbn,
                entity.BookSummary,
                entity.BookCategoryId,
                entity.BookLanguageId,
                entity.BookPrice,
                entity.BookTotalPages
            );
        }
    }
}
