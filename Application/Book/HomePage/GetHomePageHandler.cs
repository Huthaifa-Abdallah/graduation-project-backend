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
            // 1. Fetch all data
            var trendingBooks    = await _bookRepo.GetTrendingBooksAsync(10, ct);
            var newlyAddedBooks  = await _bookRepo.GetNewlyAddedBooksAsync(7, 10, ct);
            var recommendedBooks = await _bookRepo.GetRecommendedBooksAsync(10, ct);
            var categories       = await _categoryRepo.GetAllAsync(true, ct);

            // 2. Build category book cards
            var activeCategories = categories.Where(c => c.IsActive).Take(5).ToList();
            var topCategoryIds   = activeCategories.Select(c => c.Id).ToList();
            var topBooksForCategories = await _bookRepo.GetTopBooksByCategoriesAsync(topCategoryIds, 5, ct);

            var categoryBooksList = new List<CategoryBooksResponse>();
            foreach (var category in activeCategories)
            {
                var booksInCategory = topBooksForCategories.Where(b => b.CategoryId == category.Id).ToList();
                if (booksInCategory.Any())
                {
                    var cards = new List<BookCardResponse>();
                    foreach (var b in booksInCategory)
                        cards.Add(await MapToCardAsync(b, ct));

                    categoryBooksList.Add(new CategoryBooksResponse(category.Id, category.Name, cards));
                }
            }

            // 3. Build trending / recommended / newly-added card lists
            var trendingList = new List<BookCardResponse>();
            foreach (var b in trendingBooks)
                trendingList.Add(await MapToCardAsync(b, ct));

            var recommendedList = new List<BookCardResponse>();
            foreach (var b in recommendedBooks)
                recommendedList.Add(await MapToCardAsync(b, ct));

            var newlyAddedList = new List<BookCardResponse>();
            foreach (var b in newlyAddedBooks)
                newlyAddedList.Add(await MapToCardAsync(b, ct));

            return new HomePageResponse(
                TrendingBooks:    trendingList,
                RecommendedBooks: recommendedList,
                NewlyAddedBooks:  newlyAddedList,
                Categories:       categoryBooksList
            );
        }

        /// <summary>
        /// Maps a Book entity to the slim card DTO used on the home page.
        /// Price and discount info are included so the frontend can show
        /// "original vs. sale price" on the card without a second request.
        /// Full details (author, pages, EPUB URL, etc.) are fetched via GET /api/books/{id}.
        /// </summary>
        private async Task<BookCardResponse> MapToCardAsync(Domain.Entities.Book.Book book, CancellationToken ct)
        {
            var discount      = await _discountRepo.GetActiveDiscountForBookAsync(book.Id, ct);
            var effectivePrice = discount != null ? discount.CalculateEffectivePrice(book.Price) : book.Price;

            return new BookCardResponse(
                Id:                 book.Id,
                Title:              book.Title,
                AuthorName:         $"{book.Author.User.FirstName} {book.Author.User.LastName}",
                CoverImageUrl:      book.CoverImageUrl,
                Price:              book.Price,
                EffectivePrice:     effectivePrice,
                DiscountPercentage: discount?.Percentage,
                DiscountType:       discount?.Type.ToString(),
                AverageRating:      book.AverageRating
            );
        }
    }
}
