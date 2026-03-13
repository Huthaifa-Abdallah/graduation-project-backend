using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.ReaderProfile;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions
{
    public interface IReaderProfileRepository
    {
        Task<ReaderProfile?> GetByIdAsync(int id, CancellationToken ct);
        Task<ReaderProfile?> GetByUserIdAsync(int userId, CancellationToken ct);
        Task AddAsync(ReaderProfile readerProfile, CancellationToken ct);
        void Remove(ReaderProfile readerProfile);
        Task SaveChangesAsync(CancellationToken ct);
    }
}