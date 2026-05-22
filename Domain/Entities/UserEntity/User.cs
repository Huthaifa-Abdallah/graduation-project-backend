using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;
namespace Domain.Entities.UserEntity
{
    public class User
    {
        public int Id { get; private set; }
        public string FirstName { get; private set; } = default!;
        public string LastName { get; private set; } = default!;
        public string Email { get; private set; } = default!;
        public UserRole Role { get; private set; }
        public UserGender Gender { get; private set; }
        public DateTime BirthDate { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public string PasswordHash { get; private set; } = default!;
        public bool IsActive { get; private set; } = true;
        public bool IsEmailVerified { get; private set; } = false;
        public bool IsPrivateProfile { get; private set; } = false;
        public int? AvatarId { get; private set; }
        public Avatar.Avatar? Avatar { get; private set; }
        // Constructor for EF
        private User() { }

        public User(
            string firstName,
            string lastName,
            string email,
            UserRole role,
            UserGender gender,
            DateTime birthDate, 
            string hashPassword
            
            )
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Role = role;
            Gender = gender;
            BirthDate = birthDate;
            PasswordHash = hashPassword;
            CreatedAt = DateTime.UtcNow;
            IsActive = false; // User starts inactive until email is verified via OTP
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void UpdateUserPersonalInfo(
            string firstName,
            string lastName,
            UserGender gender,
            DateTime birthDate)
        {
            FirstName = firstName;
            LastName = lastName;
            Gender = gender;
            BirthDate = birthDate;
        }

        public void UpdateProfile(
            string firstName,
            string lastName,
            UserGender gender,
            DateTime birthDate,
            bool isPrivateProfile,
            int? avatarId)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name is required", nameof(firstName));

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name is required", nameof(lastName));

            FirstName = firstName;
            LastName = lastName;
            Gender = gender;
            BirthDate = birthDate;
            IsPrivateProfile = isPrivateProfile;
            AvatarId = avatarId;
        }
        public ReaderProfile.ReaderProfile? ReaderProfile { get; private set; }
        public AuthorProfile.AuthorProfile? AuthorProfile { get; private set; }
        public ICollection<Notification.Notification> Notifications { get; private set; } = new List<Notification.Notification>();
        public void UpdateUserEmail(string email)
        {
            Email = email;
        }

        public void SetPasswordHash(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash is required", nameof(passwordHash));

            PasswordHash = passwordHash;
        }

        public void VerifyEmail()
        {
            IsEmailVerified = true;
        }

    }
}
