using Application.Abstractions;
using Application.Exceptions;
using Domain.Entities.UserEntity;
using System.Threading;
using System.Threading.Tasks;

namespace Application.User.EditProfile
{
    public class EditProfileHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly IAvatarRepository _avatarRepo;
        private readonly IUnitOfWork _unitOfWork;

        public EditProfileHandler(
            IUserRepository userRepo,
            IAvatarRepository avatarRepo,
            IUnitOfWork unitOfWork)
        {
            _userRepo = userRepo;
            _avatarRepo = avatarRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int userId, EditProfileRequest request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.FirstName))
                throw new ValidationException("First name is required.");
            if (string.IsNullOrWhiteSpace(request.LastName))
                throw new ValidationException("Last name is required.");

            // Validate avatar if one is provided
            if (request.AvatarId.HasValue)
            {
                var avatar = await _avatarRepo.GetByIdAsync(request.AvatarId.Value, ct);
                if (avatar is null)
                    throw new NotFoundException($"Avatar with ID {request.AvatarId.Value} was not found.");
                if (!avatar.IsActive)
                    throw new ValidationException("The selected avatar is currently disabled.");
            }

            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);
            if (user is null)
                throw new NotFoundException("User account not found.");

            user.UpdateProfile(
                firstName: request.FirstName.Trim(),
                lastName: request.LastName.Trim(),
                gender: request.Gender,
                birthDate: request.BirthDate,
                isPrivateProfile: request.IsPrivateProfile,
                avatarId: request.AvatarId
            );

            if (user.Role == UserRole.Reader && user.ReaderProfile != null && request.DailyGoal.HasValue)
            {
                user.ReaderProfile.UpdateDailyGoal(request.DailyGoal.Value);
            }

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
