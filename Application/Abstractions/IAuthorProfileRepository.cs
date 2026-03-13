using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.AuthorProfile;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface IAuthorProfileRepository
    {
        Task<AuthorProfile?> GetByIdAsync(int id, CancellationToken ct);
        Task<AuthorProfile?> GetByUserIdAsync(int userId, CancellationToken ct);
        Task AddAsync(AuthorProfile authorProfile, CancellationToken ct);
        void Remove(AuthorProfile authorProfile);
        Task SaveChangesAsync(CancellationToken ct);
    }
}