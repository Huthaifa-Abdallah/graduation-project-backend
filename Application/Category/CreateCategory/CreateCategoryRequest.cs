using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Category.CreateCategory
{
    public record CreateCategoryRequest(
        string Name,
        string? Description = null,
        string? IconUrl = null
    );
}