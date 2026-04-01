namespace Application.Library.AddToLibrary
{
    public record AddToLibraryRequest(int UserId, int BookId, Domain.Entities.UserFavoriteBook.ReadingStatus Status = Domain.Entities.UserFavoriteBook.ReadingStatus.WantToRead);
}
