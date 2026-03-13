using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Category.UpdateCategory
{
    public record UpdateCategoryRequest(
        string Name,
        string? Description = null,
        string? IconUrl = null
    );
}