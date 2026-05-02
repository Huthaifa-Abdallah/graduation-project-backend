using System;

namespace Domain.Entities.ReaderProfile
{
    public class ReadingLog
    {
        public int Id { get; private set; }
        public int ReaderProfileId { get; private set; }
        public DateTime Date { get; private set; }
        public int MinutesRead { get; private set; }

        // Navigation property
        public ReaderProfile ReaderProfile { get; private set; } = default!;

        // EF Constructor
        private ReadingLog() { }

        public ReadingLog(int readerProfileId, DateTime date, int minutesRead)
        {
            ReaderProfileId = readerProfileId;
            Date = date.Date;
            MinutesRead = minutesRead;
        }

        public void AddMinutes(int minutes)
        {
            if (minutes <= 0)
                throw new ArgumentException("Minutes must be positive", nameof(minutes));
            MinutesRead += minutes;
        }
    }
}
