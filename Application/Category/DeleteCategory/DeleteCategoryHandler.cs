using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Abstractions;
using System.Threading;

namespace Application.Category.DeleteCategory
{
    public class DeleteCategoryHandler
    {
        private readonly ICategoryRepository _repo;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCategoryHandler(ICategoryRepository repo,
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _repo = repo;
        }

        public async Task Handle(int categoryId, CancellationToken ct)
        {
            var category = await _repo.GetByIdAsync(categoryId, ct);
            if (category is null)
                throw new InvalidOperationException("Category not found.");

            // Soft delete
            category.Deactivate();
            _repo.Update(category);
            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}