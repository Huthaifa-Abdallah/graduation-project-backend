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
        private readonly IBookRepository _bookRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly IDiscountRepository _discountRepo;

        public GetHomePageHandler(IBookRepository bookRepo, ICategoryRepository categoryRepo, IDiscountRepository discountRepo)
        {
            _bookRepo = bookRepo;
            _categoryRepo = categoryRepo;
            _discountRepo = discountRepo;
        }

        public async Task<HomePageResponse> Handle(CancellationToken ct)
        {
            // 1. Fetch data sequentially to avoid DbContext threading issues
            var trendingBooks = await _bookRepo.GetTrendingBooksAsync(10, ct);
            var newlyAddedBooks = await _bookRepo.GetNewlyAddedBooksAsync(7, 10, ct);
            var recommendedBooks = await _bookRepo.GetRecommendedBooksAsync(10, ct);
            var categories = await _categoryRepo.GetAllAsync(true, ct);

            // 2. Process category data
            var activeCategories = categories.Where(c => c.IsActive).Take(5).ToList();
            var categoryBooksList = new List<CategoryBooksResponse>();

            if (activeCategories.Any())
            {
                var topCategoriesIds = activeCategories.Select(c => c.Id).ToList();
                var topBooksForCategories = await _bookRepo.GetTopBooksByCategoriesAsync(topCategoriesIds, 5, ct);

                foreach (var category in activeCategories)
                {
                    var booksInCategory = topBooksForCategories.Where(b => b.CategoryId == category.Id).ToList();
                    
                    if (booksInCategory.Any())
                    {
                        var topBooks = new List<BookListResponse>();
                        foreach (var b in booksInCategory)
                        {
                            topBooks.Add(await MapToResponseAsync(b, ct));
                        }
                        categoryBooksList.Add(new CategoryBooksResponse(category.Id, category.Name, topBooks));
                    }
                }
            }

            // 3. Build final response with discount info
            var trendingList = new List<BookListResponse>();
            foreach (var b in trendingBooks) trendingList.Add(await MapToResponseAsync(b, ct));

            var recommendedList = new List<BookListResponse>();
            foreach (var b in recommendedBooks) recommendedList.Add(await MapToResponseAsync(b, ct));

            var newlyAddedList = new List<BookListResponse>();
            foreach (var b in newlyAddedBooks) newlyAddedList.Add(await MapToResponseAsync(b, ct));

            return new HomePageResponse(
                TrendingBooks: trendingList,
                RecommendedBooks: recommendedList,
                NewlyAddedBooks: newlyAddedList,
                Categories: categoryBooksList
            );
        }

        private async Task<BookListResponse> MapToResponseAsync(Domain.Entities.Book.Book book, CancellationToken ct)
        {
            var discount = await _discountRepo.GetActiveDiscountForBookAsync(book.Id, ct);
            var effectivePrice = discount != null ? discount.CalculateEffectivePrice(book.Price) : book.Price;

            return new BookListResponse(
                Id: book.Id,
                Title: book.Title,
                AuthorName: $"{book.Author.User.FirstName} {book.Author.User.LastName}",
                CategoryName: book.Category.Name,
                TotalPages: book.TotalPages,
                CoverImageUrl: book.CoverImageUrl,
                IsPublished: book.IsPublished,
                ViewCount: book.ViewCount,
                Price: book.Price,
                EffectivePrice: effectivePrice,
                DiscountPercentage: discount?.Percentage,
                DiscountType: discount?.Type.ToString()
            );
        }
    }
}
