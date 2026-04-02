using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using System;
using System.Threading;
using System.Threading.Tasks;

using CategoryEntity = Domain.Entities.Category.Category;

namespace Application.Category.CreateCategory
{
    public class CreateCategoryHandler
    {
        private readonly ICategoryRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public CreateCategoryHandler(ICategoryRepository repo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repo = repo;
        }

        public async Task<CreateCategoryResponse> Handle(CreateCategoryRequest req, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(req.Name))
                throw new ArgumentException("Category name is required.");

            var name = req.Name.Trim();

            var exists = await _repo.NameExistsAsync(name, excludeCategoryId: null, ct);
            if (exists)
                throw new InvalidOperationException("Category name already exists.");

            var category = new Domain.Entities.Category.Category(
                name: name,
                description: req.Description?.Trim(),
                iconUrl: req.IconUrl?.Trim()
            );

            await _repo.AddAsync(category, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return new CreateCategoryResponse(category.Id);
        }
    }
}