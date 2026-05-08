using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.UserEntity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Author.Dashboard
{
    public class GetAuthorBooksHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly IBookRepository _bookRepo;

        public GetAuthorBooksHandler(IUserRepository userRepo, IBookRepository bookRepo)
        {
            _userRepo = userRepo;
            _bookRepo = bookRepo;
        }

        public async Task<GetAuthorBooksResponse> Handle(int userId, CancellationToken ct)
        {
            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);
            if (user == null || user.Role != UserRole.Author || user.AuthorProfile == null)
            {
                throw new NotFoundException("Author Profile not found.");
            }

            // Get all books for the author, including unpublished
            var authorBooks = await _bookRepo.GetByAuthorIdAsync(user.AuthorProfile.Id, includeUnpublished: true, ct);

            var bookDtos = authorBooks.Select(b => new GetAuthorBooksDto(
                b.Id,
                b.Title,
                b.CoverImageUrl,
                b.Category?.Name ?? "Unknown",
                b.CreatedAt,
                b.IsPublished,
                b.ViewCount,
                b.ReadCount,
                b.AverageRating
            )).OrderByDescending(b => b.CreatedAt).ToList();

            return new GetAuthorBooksResponse(bookDtos);
        }
    }
}
