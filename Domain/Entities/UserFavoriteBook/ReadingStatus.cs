using System;

namespace Domain.Entities.UserFavoriteBook
{
    public enum ReadingStatus : byte
    {
        WantToRead = 0,
        CurrentlyReading = 1,
        Read = 2
    }
}
