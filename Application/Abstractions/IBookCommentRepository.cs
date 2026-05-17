using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DomainBookComment = Domain.Entities.BookComment.BookComment;

namespace Application.Abstractions
{
    public interface IBookCommentRepository
    {
        Task<DomainBookComment?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<DomainBookComment>> GetByBookIdAsync(int bookId, int pageNumber, int pageSize, CancellationToken ct = default);
        Task<int> GetTotalCountByBookIdAsync(int bookId, CancellationToken ct = default);
        Task AddAsync(DomainBookComment comment, CancellationToken ct = default);
        Task UpdateAsync(DomainBookComment comment, CancellationToken ct = default);
        Task DeleteAsync(DomainBookComment comment, CancellationToken ct = default);
    }
}
