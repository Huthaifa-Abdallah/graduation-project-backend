using System.Collections.Generic;

namespace Application.Author.Dashboard
{
    public record GetAuthorBooksResponse(
        List<GetAuthorBooksDto> Books
    );
}
