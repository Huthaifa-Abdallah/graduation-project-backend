using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using Domain.Entities.Category;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using CategoryEntity = Domain.Entities.Category.Category;

namespace Infrastructure.Repos
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _db;

        public CategoryRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public Task<Category?> GetByIdAsync(int id, CancellationToken ct)
        {
            return _db.Categories
                .Include(c => c.Books)
                .FirstOrDefaultAsync(c => c.Id == id, ct);
        }

        public Task<Category?> GetByNameAsync(string name, CancellationToken ct)
        {
            return _db.Categories
                .FirstOrDefaultAsync(c => c.Name == name, ct);
        }

        public Task<List<Category>> GetAllAsync(bool includeInactive, CancellationToken ct)
        {
            var query = _db.Categories.AsQueryable();

            if (!includeInactive)
                query = query.Where(c => c.IsActive);

            return query
                .Include(c => c.Books)
                .OrderBy(c => c.Name)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public Task<List<Category>> GetActiveAsync(CancellationToken ct)
        {
            return _db.Categories
                .Where(c => c.IsActive)
                .Include(c => c.Books)
                .OrderBy(c => c.Name)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task AddAsync(Category category, CancellationToken ct)
        {
            await _db.Categories.AddAsync(category, ct);
        }

        public void Update(Category category)
        {
            _db.Categories.Update(category);
        }

        public void Remove(Category category)
        {
            _db.Categories.Remove(category);
        }

        public Task<bool> NameExistsAsync(string name, int? excludeCategoryId, CancellationToken ct)
        {
            var query = _db.Categories.Where(c => c.Name == name);

            if (excludeCategoryId.HasValue)
                query = query.Where(c => c.Id != excludeCategoryId.Value);

            return query.AnyAsync(ct);
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            return _db.SaveChangesAsync(ct);
        }
    }
}