using System;

namespace Domain.Entities.AppSetting
{
    public class AppSetting
    {
        public string Key { get; private set; } = default!;
        public string Value { get; private set; } = default!;
        public DateTime UpdatedAt { get; private set; }

        // EF Constructor
        private AppSetting() { }

        public AppSetting(string key, string value)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Key is required", nameof(key));

            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Value is required", nameof(value));

            Key = key;
            Value = value;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateValue(string newValue)
        {
            if (string.IsNullOrWhiteSpace(newValue))
                throw new ArgumentException("Value is required", nameof(newValue));

            Value = newValue;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
