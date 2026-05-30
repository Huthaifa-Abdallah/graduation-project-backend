using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using Application.Category.Common;
using System;
using System.Threading;
using System.Threading.Tasks;
namespace Application.Category.GetCategoryById
{
    public class GetCategoryByIdHandler
    {
        private readonly ICategoryRepository _repo;

        public GetCategoryByIdHandler(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public async Task<CategoryResponse> Handle(int categoryId, CancellationToken ct)
        {
            var category = await _repo.GetByIdAsync(categoryId, ct);

            if (category is null)
                throw new InvalidOperationException("Category not found.");

            return new CategoryResponse(
                category.Id,
                category.Name,
                category.Description,
                category.IconUrl,
                category.IsActive,
                category.Books.Count(b => b.IsPublished)
            );
        }
    }
}