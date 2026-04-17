using System;
using System.Collections.Generic;

namespace Domain.Entities.Language
{
    public class Language
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = default!;
        public DateTime CreatedAt { get; private set; }

        // Navigation property
        public ICollection<Book.Book> Books { get; private set; } = new List<Book.Book>();

        private Language() { }

        public Language(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Language name is required.");

            Name = name.Trim();
            CreatedAt = DateTime.UtcNow;
        }
    }
}
