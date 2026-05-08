using Application.Abstractions;
using Application.Book.Common;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Application.Book.HomePage
{
    public class GetHomePageHandler
    {
        private readonly IHomePageQueryService _queryService;

        public GetHomePageHandler(IHomePageQueryService queryService)
        {
            _queryService = queryService;
        }

        public async Task<HomePageResponse> Handle(CancellationToken ct)
        {
            // 1. Fetch all home-page data in parallel via the query service 🚀
            var data = await _queryService.GetHomePageDataAsync(ct);

            // 2. Process category data (top 5 active categories, top 5 books each)
            var activeCategories = data.Categories.Where(c => c.IsActive).Take(5).ToList();
            var categoryBooksList = new List<CategoryBooksResponse>();

            foreach (var category in activeCategories)
            {
                var booksInCategory = data.TopBooksForCategories
                    .Where(b => b.CategoryId == category.Id)
                    .ToList();

                if (booksInCategory.Any())
                {
                    var topBooks = booksInCategory.Select(MapToResponse).ToList();
                    categoryBooksList.Add(new CategoryBooksResponse(category.Id, category.Name, topBooks));
                }
            }

            // 3. Build the final response
            return new HomePageResponse(
                TrendingBooks: data.TrendingBooks.Select(MapToResponse).ToList(),
                RecommendedBooks: data.RecommendedBooks.Select(MapToResponse).ToList(),
                NewlyAddedBooks: data.NewlyAddedBooks.Select(MapToResponse).ToList(),
                Categories: categoryBooksList
            );
        }

        // Helper Method for mapping
        private static BookListResponse MapToResponse(Domain.Entities.Book.Book book)
        {
            return new BookListResponse(
                Id: book.Id,
                Title: book.Title,
                AuthorName: $"{book.Author.User.FirstName} {book.Author.User.LastName}",
                CategoryName: book.Category.Name,
                TotalPages: book.TotalPages,
                CoverImageUrl: book.CoverImageUrl,
                IsPublished: book.IsPublished,
                ViewCount: book.ViewCount
            );
        }
    }
}
