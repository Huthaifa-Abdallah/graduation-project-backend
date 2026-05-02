using System;
using System.Collections.Generic;

namespace Domain.Entities.Avatar
{
    public class Avatar
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = default!;
        public string ImageUrl { get; private set; } = default!;
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Navigation: users who have this avatar selected
        public ICollection<UserEntity.User> Users { get; private set; } = new List<UserEntity.User>();

        // EF constructor
        private Avatar() { }

        public Avatar(string name, string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Avatar name is required.", nameof(name));

            if (string.IsNullOrWhiteSpace(imageUrl))
                throw new ArgumentException("Avatar image URL is required.", nameof(imageUrl));

            Name = name.Trim();
            ImageUrl = imageUrl.Trim();
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        public void Update(string name, string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Avatar name is required.", nameof(name));

            if (string.IsNullOrWhiteSpace(imageUrl))
                throw new ArgumentException("Avatar image URL is required.", nameof(imageUrl));

            Name = name.Trim();
            ImageUrl = imageUrl.Trim();
        }

        public void SetActive(bool isActive)
        {
            IsActive = isActive;
        }
    }
}
