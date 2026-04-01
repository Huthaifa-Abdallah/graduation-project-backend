namespace Application.Library.GetMyLibrary
{
    public record GetMyLibraryRequest(int UserId, Domain.Entities.UserFavoriteBook.ReadingStatus? Status = null, int PageNumber = 1, int PageSize = 10);
}
