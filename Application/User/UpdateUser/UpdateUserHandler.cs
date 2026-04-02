using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.User.UpdateUser
{
    public class UpdateUserHandler
    {
        private readonly IUserRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateUserHandler(IUserRepository repo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repo = repo;
        }

        public async Task Handle(int id, UpdateUserRequest req, CancellationToken ct)
        {
            var user = await _repo.GetByIdAsync(id, ct);
            if (user is null) throw new NotFoundException("User", id);

            if (string.IsNullOrWhiteSpace(req.FirstName))
                throw new ValidationException("FirstName is required.");

            if (string.IsNullOrWhiteSpace(req.LastName))
                throw new ValidationException("LastName is required.");

            user.UpdateUserPersonalInfo(
                firstName: req.FirstName.Trim(),
                lastName: req.LastName.Trim(),
                gender: req.Gender,
                birthDate: req.BirthDate
            );

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}