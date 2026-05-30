using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using FavoriteEntity = Domain.Entities.UserFavoriteBook.UserFavoriteBook;

namespace Application.Abstractions
{
    public interface IUserFavoriteBookRepository
    {
        Task<bool> ExistsAsync(int readerProfileId, int bookId, CancellationToken ct);
        Task<FavoriteEntity?> GetAsync(int readerProfileId, int bookId, CancellationToken ct);
        Task AddAsync(FavoriteEntity favorite, CancellationToken ct);
        Task RemoveAsync(int readerProfileId, int bookId, CancellationToken ct);
        Task<(List<FavoriteEntity> Items, int TotalCount)> GetLibraryAsync(int readerProfileId, Domain.Entities.UserFavoriteBook.ReadingStatus? status, int pageNumber, int pageSize, CancellationToken ct);
        Task<Dictionary<int, Domain.Entities.UserFavoriteBook.ReadingStatus>> GetStatusesForBooksAsync(int readerProfileId, List<int> bookIds, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
