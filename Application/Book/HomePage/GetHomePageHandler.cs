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
        private readonly IAppSettingRepository _settingRepo;

        public GetHomePageHandler(IBookRepository bookRepo, ICategoryRepository categoryRepo, IDiscountRepository discountRepo, IAppSettingRepository settingRepo)
        {
            _bookRepo = bookRepo;
            _categoryRepo = categoryRepo;
            _discountRepo = discountRepo;
            _settingRepo = settingRepo;
        }

        public async Task<HomePageResponse> Handle(CancellationToken ct)
        {
            // 1. Fetch all data
            var trendingBooks    = await _bookRepo.GetTrendingBooksAsync(10, ct);
            var newlyAddedBooks  = await _bookRepo.GetNewlyAddedBooksAsync(7, 10, ct);
            var recommendedBooks = await _bookRepo.GetRecommendedBooksAsync(10, ct);
            var categories       = await _categoryRepo.GetAllAsync(true, ct);

            // 2. Fetch setting for token calculation
            var setting = await _settingRepo.GetByKeyAsync(AppSettingKeys.TokensPerUSD, ct);
            var tokensPerUSD = decimal.TryParse(setting?.Value, out var rate) ? rate : 10m;

            // 3. Build category book cards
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
                        cards.Add(MapToCard(b, tokensPerUSD));

                    categoryBooksList.Add(new CategoryBooksResponse(category.Id, category.Name, cards));
                }
            }

            // 4. Build trending / recommended / newly-added card lists
            var trendingList = new List<BookCardResponse>();
            foreach (var b in trendingBooks)
                trendingList.Add(MapToCard(b, tokensPerUSD));

            var recommendedList = new List<BookCardResponse>();
            foreach (var b in recommendedBooks)
                recommendedList.Add(MapToCard(b, tokensPerUSD));

            var newlyAddedList = new List<BookCardResponse>();
            foreach (var b in newlyAddedBooks)
                newlyAddedList.Add(MapToCard(b, tokensPerUSD));

            return new HomePageResponse(
                TrendingBooks:    trendingList,
                RecommendedBooks: recommendedList,
                NewlyAddedBooks:  newlyAddedList,
                Categories:       categoryBooksList
            );
        }

        /// <summary>
        /// Maps a Book entity to the slim card DTO used on the home page.
        /// Price in USD and tokens are mapped.
        /// </summary>
        private BookCardResponse MapToCard(Domain.Entities.Book.Book book, decimal tokensPerUSD)
        {
            var priceTokens = book.Price * tokensPerUSD;

            return new BookCardResponse(
                Id:                 book.Id,
                Title:              book.Title,
                AuthorName:         book.Author?.User is not null ? $"{book.Author.User.FirstName} {book.Author.User.LastName}" : "Unknown",
                CoverImageUrl:      book.CoverImageUrl,
                PriceUSD:           book.Price,
                PriceTokens:        priceTokens,
                AverageRating:      book.AverageRating
            );
        }
    }
}
