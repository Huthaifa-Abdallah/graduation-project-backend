using Domain.Entities.UserEntity;
using Domain.Entities.ReaderProfile;
using Domain.Entities.AuthorProfile;
using Application.Abstractions;
using Application.Exceptions;
using Application.Otp.SendOtp;
using Domain.Entities.Otp;
using System.Threading;
using System.Threading.Tasks;

namespace Application.User.Create_User
{
    public class CreateUserHandler
    {
        private readonly IUserRepository _userRepo;
        private readonly IReaderProfileRepository _readerRepo;
        private readonly IAuthorProfileRepository _authorRepo;
        private readonly SendOtpHandler _sendOtpHandler;
        private readonly IUnitOfWork _unitOfWork;

        public CreateUserHandler(
            IUserRepository userRepo,
            IReaderProfileRepository readerRepo,
            IAuthorProfileRepository authorRepo,
            SendOtpHandler sendOtpHandler,
            IUnitOfWork unitOfWork)
        {
            _userRepo = userRepo;
            _readerRepo = readerRepo;
            _authorRepo = authorRepo;
            _sendOtpHandler = sendOtpHandler;
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateUserResponse> Handle(CreateUserRequest req, CancellationToken ct)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(req.FirstName))
                throw new ValidationException("FirstName is required.");
            if (string.IsNullOrWhiteSpace(req.LastName))
                throw new ValidationException("LastName is required.");
            if (string.IsNullOrWhiteSpace(req.Email))
                throw new ValidationException("Email is required.");
            if (string.IsNullOrWhiteSpace(req.Password))
                throw new ValidationException("Password is required.");
            if (string.IsNullOrWhiteSpace(req.ConfirmPassword))
                throw new ValidationException("ConfirmPassword is required.");
            if (req.Password != req.ConfirmPassword)
                throw new ValidationException("Password and ConfirmPassword do not match.");

            var email = req.Email.Trim().ToLowerInvariant();
            var exists = await _userRepo.EmailExistsAsync(email, excludeUserId: null, ct);
            if (exists)
                throw new ConflictException("Email already exists.");

            // Hash password
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(req.Password);

            // Create User
            var user = new Domain.Entities.UserEntity.User(
                firstName: req.FirstName.Trim(),
                lastName: req.LastName.Trim(),
                email: email,
                role: req.Role,
                gender: req.Gender,
                birthDate: req.BirthDate,
                hashPassword: passwordHash
            );

            await _userRepo.AddAsync(user, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            // 🆕 Create Profile based on Role
            if (req.Role == UserRole.Reader)
            {
                var readerProfile = new ReaderProfile(user.Id);
                await _readerRepo.AddAsync(readerProfile, ct);
            }
            else if (req.Role == UserRole.Author)
            {
                // For Author, we need Bio from request
                var bio = req.AuthorBio ?? "No bio provided";
                var authorProfile = new AuthorProfile(user.Id, bio, req.AuthorWebsite);
                await _authorRepo.AddAsync(authorProfile, ct);
            }
            // Admin doesn't need a profile

            await _unitOfWork.SaveChangesAsync(ct);


            // Send OTP for Email Verification — activates the user upon success
            await _sendOtpHandler.Handle(new SendOtpRequest(user.Email, OtpPurpose.EmailVerification), ct);

            return new CreateUserResponse(user.Id);
        }
    }
}