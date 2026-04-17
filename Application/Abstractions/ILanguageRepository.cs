using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LanguageEntity = Domain.Entities.Language.Language;

namespace Application.Abstractions
{
    public interface ILanguageRepository
    {
        Task<LanguageEntity?> GetByIdAsync(int id, CancellationToken ct);
        Task<bool> NameExistsAsync(string name, CancellationToken ct);
        Task<List<LanguageEntity>> GetAllAsync(CancellationToken ct);
        Task AddAsync(LanguageEntity language, CancellationToken ct);
        void Remove(LanguageEntity language);
        Task<int> GetBookCountAsync(int languageId, CancellationToken ct);
    }
}
