using Domain.Entities.UserEntity;
using Domain.Entities.ReaderProfile;
using Domain.Entities.AuthorProfile;
using Application.Abstractions;
using Application.Otp.SendOtp;
using BCrypt.Net;
using Domain.Entities.Otp;
using System;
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

        public CreateUserHandler(
            IUserRepository userRepo,
            IReaderProfileRepository readerRepo,
            IAuthorProfileRepository authorRepo,
            SendOtpHandler sendOtpHandler)
        {
            _userRepo = userRepo;
            _readerRepo = readerRepo;
            _authorRepo = authorRepo;
            _sendOtpHandler = sendOtpHandler;
        }

        public async Task<CreateUserResponse> Handle(CreateUserRequest req, CancellationToken ct)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(req.FirstName))
                throw new ArgumentException("FirstName is required.");
            if (string.IsNullOrWhiteSpace(req.LastName))
                throw new ArgumentException("LastName is required.");
            if (string.IsNullOrWhiteSpace(req.Email))
                throw new ArgumentException("Email is required.");
            if (string.IsNullOrWhiteSpace(req.Password))
                throw new ArgumentException("Password is required.");
            if (string.IsNullOrWhiteSpace(req.ConfirmPassword))
                throw new ArgumentException("ConfirmPassword is required.");
            if (req.Password != req.ConfirmPassword)
                throw new ArgumentException("Password and ConfirmPassword do not match.");

            var email = req.Email.Trim().ToLowerInvariant();
            var exists = await _userRepo.EmailExistsAsync(email, excludeUserId: null, ct);
            if (exists)
                throw new InvalidOperationException("Email already exists.");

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
            await _userRepo.SaveChangesAsync(ct);

            //// 🆕 Create Profile based on Role
            //if (req.Role == UserRole.Reader)
            //{
            //    var readerProfile = new ReaderProfile(user.Id);
            //    await _readerRepo.AddAsync(readerProfile, ct);
            //    await _readerRepo.SaveChangesAsync(ct);
            //}
            //else if (req.Role == UserRole.Author)
            //{
            //    // For Author, we need Bio from request
            //    var bio = req.AuthorBio ?? "No bio provided";
            //    var authorProfile = new AuthorProfile(user.Id, bio, req.AuthorWebsite);
            //    await _authorRepo.AddAsync(authorProfile, ct);
            //    await _authorRepo.SaveChangesAsync(ct);
            //}
            //// Admin doesn't need a profile

            // 🆕 Send OTP for Email Verification
            await _sendOtpHandler.Handle(new SendOtpRequest(user.Email, OtpPurpose.EmailVerification), ct);

            return new CreateUserResponse(user.Id);
        }
    }
}