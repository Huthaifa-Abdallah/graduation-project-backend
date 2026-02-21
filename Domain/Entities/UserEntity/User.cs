using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        // Constructor for EF
        private User() { }

        public User(
            string firstName,
            string lastName,
            string email,
            UserRole role,
            UserGender gender,
            DateTime birthDate)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Role = role;
            Gender = gender;
            BirthDate = birthDate;
            CreatedAt = DateTime.UtcNow;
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

        public void UpdateUserEmail(string email)
        {
            Email = email;
        }


    }
}
