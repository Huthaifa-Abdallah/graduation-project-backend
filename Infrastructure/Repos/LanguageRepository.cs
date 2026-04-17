using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions;
using LanguageEntity = Domain.Entities.Language.Language;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repos
{
    public class LanguageRepository : ILanguageRepository
    {
        private readonly ApplicationDbContext _context;

        public LanguageRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<LanguageEntity?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _context.Languages.FirstOrDefaultAsync(l => l.Id == id, ct);
        }

        public async Task<bool> NameExistsAsync(string name, CancellationToken ct)
        {
            return await _context.Languages.AnyAsync(l => l.Name.ToLower() == name.ToLower(), ct);
        }

        public async Task<List<LanguageEntity>> GetAllAsync(CancellationToken ct)
        {
            return await _context.Languages.ToListAsync(ct);
        }

        public async Task AddAsync(LanguageEntity language, CancellationToken ct)
        {
            await _context.Languages.AddAsync(language, ct);
        }

        public void Remove(LanguageEntity language)
        {
            _context.Languages.Remove(language);
        }

        public async Task<int> GetBookCountAsync(int languageId, CancellationToken ct)
        {
            return await _context.Books.CountAsync(b => b.LanguageId == languageId, ct);
        }
    }
}
