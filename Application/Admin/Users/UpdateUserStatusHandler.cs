using Application.Abstractions;
using Application.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Admin.Users
{
    public record UpdateUserStatusRequest(bool IsActive);

    public class UpdateUserStatusHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateUserStatusHandler(IUserRepository userRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int userId, UpdateUserStatusRequest request, CancellationToken ct)
        {
            var user = await _userRepository.GetByIdAsync(userId, ct);
            if (user is null)
            {
                throw new NotFoundException("User", userId);
            }

            if (request.IsActive)
            {
                user.Activate();
                user.VerifyEmail();
            }
            else
            {
                user.Deactivate();
            }

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
