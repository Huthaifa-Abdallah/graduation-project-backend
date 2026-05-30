using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using Application.Category.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Category.GetCategories
{
    public class GetCategoriesHandler
    {
        private readonly ICategoryRepository _repo;

        public GetCategoriesHandler(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<CategoryResponse>> Handle(bool includeInactive, CancellationToken ct)
        {
            var categories = await _repo.GetAllAsync(includeInactive, ct);

            return categories.Select(c => new CategoryResponse(
                c.Id,
                c.Name,
                c.Description,
                c.IconUrl,
                c.IsActive,
                c.Books.Count(b => b.IsPublished)
            )).ToList();
        }
    }
}