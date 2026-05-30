using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Application.Book.CreateBook
{
    public record CreateBookRequest(
        string Title,
        string Isbn,
        int? AuthorId,
        int CategoryId,
        int TotalPages,
        string EpubFileUrl,
        decimal Price,
        string? License = null,
        string? Description = null,
        string? CoverImageUrl = null,
        int? LanguageId = null,
        int? PublishedYear = null,
        string? ExternalAuthorName = null
    );

}