using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Book.UpdateBook
{
    public record UpdateBookRequest(
        string Title,
        string Isbn,
        string? Description,
        int CategoryId,
        int TotalPages,
        string? CoverImageUrl,
        int? LanguageId,
        int? PublishedYear,
        decimal Price,
        string? License,
        int? AuthorId,
        string EpubFileUrl,
        string? ExternalAuthorName = null
    );

}