namespace Application.Library.GetMyLibrary
{
    public record GetMyLibraryRequest(int UserId, int PageNumber = 1, int PageSize = 10);
}
