using System;

namespace Domain.Entities.ReaderLevel
{
    public class ReaderLevel
    {
        public int Id { get; private set; }
        public int LevelNumber { get; private set; }
        public string Name { get; private set; } = default!;
        public string? Description { get; private set; }
        public string? IconUrl { get; private set; }
        public int MinTokens { get; private set; }
        public int? MaxTokens { get; private set; }
        public bool IsDefault { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // EF Constructor
        private ReaderLevel() { }

        public ReaderLevel(int levelNumber, string name, string? description, string? iconUrl, int minTokens, int? maxTokens, bool isDefault = false)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Level name is required.", nameof(name));
            if (minTokens < 0)
                throw new ArgumentException("MinTokens cannot be negative.", nameof(minTokens));
            if (maxTokens.HasValue && maxTokens.Value <= minTokens)
                throw new ArgumentException("MaxTokens must be greater than MinTokens.", nameof(maxTokens));

            LevelNumber = levelNumber;
            Name = name;
            Description = description;
            IconUrl = iconUrl;
            MinTokens = minTokens;
            MaxTokens = maxTokens;
            IsDefault = isDefault;
            CreatedAt = DateTime.UtcNow;
        }

        public void UpdateInfo(int levelNumber, string name, string? description, string? iconUrl, int minTokens, int? maxTokens)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Level name is required.", nameof(name));
            if (minTokens < 0)
                throw new ArgumentException("MinTokens cannot be negative.", nameof(minTokens));
            if (maxTokens.HasValue && maxTokens.Value <= minTokens)
                throw new ArgumentException("MaxTokens must be greater than MinTokens.", nameof(maxTokens));

            LevelNumber = levelNumber;
            Name = name;
            Description = description;
            IconUrl = iconUrl;
            MinTokens = minTokens;
            MaxTokens = maxTokens;
        }

        public void SetAsDefault()
        {
            IsDefault = true;
        }

        public void UnsetDefault()
        {
            IsDefault = false;
        }
    }
}
