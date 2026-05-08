using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions;
using Domain.Entities.Discount;
using Infrastructure.Data;

namespace Infrastructure.Repos
{
    public class TokenTransactionRepository : ITokenTransactionRepository
    {
        private readonly ApplicationDbContext _db;

        public TokenTransactionRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(TokenTransaction transaction, CancellationToken ct)
        {
            await _db.TokenTransactions.AddAsync(transaction, ct);
        }
    }
}
