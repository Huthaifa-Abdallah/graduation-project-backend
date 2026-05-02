using System;
using System.Collections.Generic;
using Domain.Entities.UserEntity;

namespace Domain.Entities.ReaderProfile
{
    public class ReaderProfile
    {
        public int Id { get; private set; }
        public int UserId { get; private set; }

        // Reading Stats
        public int TotalReadingTimeMinutes { get; private set; }
        public int BooksReadCount { get; private set; }

        // Streak System
        public int CurrentStreak { get; private set; }
        public int LongestStreak { get; private set; }
        public DateTime? LastReadDate { get; private set; }

        // Token/XP System
        public int TokenBalance { get; private set; }
        public int TotalTokensEarned { get; private set; }
        public int DailyGoal { get; private set; } = 30; // Default 30 minutes daily goal

        public DateTime CreatedAt { get; private set; }

        // 🔧 Navigation Properties - استخدم full namespace
        public User User { get; private set; } = default!;
        public ICollection<ReadingSession.ReadingSession> ReadingSessions { get; private set; } = new List<ReadingSession.ReadingSession>();
        public ICollection<UserFavoriteBook.UserFavoriteBook> FavoriteBooks { get; private set; } = new List<UserFavoriteBook.UserFavoriteBook>();
        public ICollection<Quote.Quote> Quotes { get; private set; } = new List<Quote.Quote>();
        public ICollection<BookReview.BookReview> Reviews { get; private set; } = new List<BookReview.BookReview>();
        public ICollection<ReadingLog> ReadingLogs { get; private set; } = new List<ReadingLog>();

        // EF Constructor
        private ReaderProfile() { }

        public ReaderProfile(int userId)
        {
            UserId = userId;
            TotalReadingTimeMinutes = 0;
            BooksReadCount = 0;
            CurrentStreak = 0;
            LongestStreak = 0;
            TokenBalance = 0;
            TotalTokensEarned = 0;
            CreatedAt = DateTime.UtcNow;
        }

        // 📖 Reading Time Methods
        public void AddReadingTime(int minutes)
        {
            if (minutes <= 0)
                throw new ArgumentException("Reading time must be positive", nameof(minutes));

            TotalReadingTimeMinutes += minutes;

            // IMPORTANT: update streak BEFORE setting LastReadDate,
            // otherwise daysDiff is always 0 and the streak never increments.
            UpdateStreak();
            LastReadDate = DateTime.UtcNow;
        }

        // 🔥 Streak Methods
        private void UpdateStreak()
        {
            var today = DateTime.UtcNow.Date;

            if (LastReadDate == null)
            {
                // First time reading
                CurrentStreak = 1;
            }
            else
            {
                var lastRead = LastReadDate.Value.Date;
                var daysDiff = (today - lastRead).Days;

                if (daysDiff == 0)
                {
                    // Same day - streak continues
                    return;
                }
                else if (daysDiff == 1)
                {
                    // Next day - increment streak
                    CurrentStreak++;

                    if (CurrentStreak > LongestStreak)
                        LongestStreak = CurrentStreak;
                }
                else
                {
                    // Streak broken
                    CurrentStreak = 1;
                }
            }
        }

        public void ResetStreak()
        {
            CurrentStreak = 0;
        }

        // 🪙 Token Methods
        public void AddTokens(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Token amount must be positive", nameof(amount));

            TokenBalance += amount;
            TotalTokensEarned += amount;
        }

        public void SpendTokens(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Token amount must be positive", nameof(amount));

            if (TokenBalance < amount)
                throw new InvalidOperationException("Insufficient token balance");

            TokenBalance -= amount;
        }

        // 📚 Book Completion
        public void MarkBookAsRead()
        {
            BooksReadCount++;
        }

        public void UpdateDailyGoal(int newGoal)
        {
            if (newGoal < 5 || newGoal > 1440)
                throw new ArgumentException("Daily goal must be between 5 and 1440 minutes.");

            DailyGoal = newGoal;
        }
    }
}