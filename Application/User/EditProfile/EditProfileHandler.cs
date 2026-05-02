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
        private readonly IUnitOfWork _unitOfWork;

        public EditProfileHandler(IUserRepository userRepo, IUnitOfWork unitOfWork)
        {
            _userRepo = userRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(int userId, EditProfileRequest request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.FirstName))
                throw new ValidationException("First name is required.");
            if (string.IsNullOrWhiteSpace(request.LastName))
                throw new ValidationException("Last name is required.");

            var user = await _userRepo.GetByIdWithProfilesAsync(userId, ct);
            if (user is null)
                throw new NotFoundException("User account not found.");

            user.UpdateProfile(
                firstName: request.FirstName.Trim(),
                lastName: request.LastName.Trim(),
                gender: request.Gender,
                birthDate: request.BirthDate,
                isPrivateProfile: request.IsPrivateProfile,
                profilePictureUrl: request.ProfilePictureUrl?.Trim()
            );

            if (user.Role == UserRole.Reader && user.ReaderProfile != null && request.DailyGoal.HasValue)
            {
                user.ReaderProfile.UpdateDailyGoal(request.DailyGoal.Value);
            }

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
