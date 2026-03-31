namespace Application.ReadingSession.GetMySessions
{
    public record GetMySessionsRequest(int UserId, int PageNumber = 1, int PageSize = 10, bool? Completed = null);
}
