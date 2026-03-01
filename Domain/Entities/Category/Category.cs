using System;
using System.Collections.Generic;

namespace Domain.Entities.Category
{
    public class Category
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = default!;
        public string? Description { get; private set; }
        public string? IconUrl { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // 🔧 Navigation Properties
        public ICollection<Book.Book> Books { get; private set; } = new List<Book.Book>();

        // EF Constructor
        private Category() { }

        public Category(string name, string? description = null, string? iconUrl = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Category name is required", nameof(name));

            Name = name;
            Description = description;
            IconUrl = iconUrl;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }

        public void UpdateInfo(string name, string? description, string? iconUrl)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Category name is required", nameof(name));

            Name = name;
            Description = description;
            IconUrl = iconUrl;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void Activate()
        {
            IsActive = true;
        }
    }
}