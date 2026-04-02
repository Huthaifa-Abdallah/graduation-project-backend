using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using System;
using System.Threading;

namespace Application.Category.UpdateCategory
{
    public class UpdateCategoryHandler
    {
        private readonly ICategoryRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCategoryHandler(ICategoryRepository repo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repo = repo;
        }

        public async Task Handle(int categoryId, UpdateCategoryRequest req, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.Name))
                throw new ArgumentException("Category name is required.");

            var category = await _repo.GetByIdAsync(categoryId, ct);
            if (category is null)
                throw new InvalidOperationException("Category not found.");

            var name = req.Name.Trim();

            var exists = await _repo.NameExistsAsync(name, excludeCategoryId: categoryId, ct);
            if (exists)
                throw new InvalidOperationException("Category name already exists.");

            category.UpdateInfo(
                name: name,
                description: req.Description?.Trim(),
                iconUrl: req.IconUrl?.Trim()
            );

            _repo.Update(category);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}