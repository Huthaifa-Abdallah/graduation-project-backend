using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.User.UpdateEmail
{
    public class UpdateUserEmailHandler
    {

        private readonly IUserRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateUserEmailHandler(IUserRepository repo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repo = repo;
        }

        public async Task Handle(int id, UpdateUserEmailRequest req, CancellationToken ct)
        {
            var user = await _repo.GetByIdAsync(id, ct);
            if (user is null) throw new NotFoundException("User", id);

            if (string.IsNullOrWhiteSpace(req.Email))
                throw new ValidationException("Email is required.");

            var email = req.Email.Trim().ToLowerInvariant();

            // Unique check excluding current user
            var exists = await _repo.EmailExistsAsync(email, excludeUserId: id, ct);
            if (exists)
                throw new ConflictException("Email already exists.");

            user.UpdateUserEmail(email);

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}