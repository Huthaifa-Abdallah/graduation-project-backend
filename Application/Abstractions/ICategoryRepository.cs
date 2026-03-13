using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Entities.Category;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using CategoryEntity = Domain.Entities.Category.Category;

namespace Application.Abstractions
{
    public interface ICategoryRepository
    {
        Task<CategoryEntity?> GetByIdAsync(int id, CancellationToken ct);
        Task<CategoryEntity?> GetByNameAsync(string name, CancellationToken ct);
        Task<List<CategoryEntity>> GetAllAsync(bool includeInactive, CancellationToken ct);
        Task<List<CategoryEntity>> GetActiveAsync(CancellationToken ct);
        Task AddAsync(CategoryEntity category, CancellationToken ct);
        void Update(CategoryEntity category);
        void Remove(CategoryEntity category);
        Task<bool> NameExistsAsync(string name, int? excludeCategoryId, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}