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
        private readonly IUserFavoriteBookRepository _favRepo;
        private readonly IReaderProfileRepository _readerRepo;

        public GetHomePageHandler(
            IBookRepository bookRepo,
            ICategoryRepository categoryRepo,
            IDiscountRepository discountRepo,
            IAppSettingRepository settingRepo,
            IUserFavoriteBookRepository favRepo,
            IReaderProfileRepository readerRepo)
        {
            _bookRepo = bookRepo;
            _categoryRepo = categoryRepo;
            _discountRepo = discountRepo;
            _settingRepo = settingRepo;
            _favRepo = favRepo;
            _readerRepo = readerRepo;
        }

        public async Task<HomePageResponse> Handle(int? currentUserId, CancellationToken ct)
        {
            // 1. Fetch all data
            var trendingBooks    = await _bookRepo.GetTrendingBooksAsync(10, ct);
            var newlyAddedBooks  = await _bookRepo.GetNewlyAddedBooksAsync(7, 10, ct);
            var recommendedBooks = await _bookRepo.GetRecommendedBooksAsync(10, ct);
            var categories       = await _categoryRepo.GetAllAsync(true, ct);

            // 2. Fetch setting for token calculation
            var setting = await _settingRepo.GetByKeyAsync(AppSettingKeys.TokensPerUSD, ct);
            var tokensPerUSD = decimal.TryParse(setting?.Value, out var rate) ? rate : 10m;

            // 3. Collect ALL book IDs across every section for a single batch query
            var allBooks = new List<Domain.Entities.Book.Book>();
            allBooks.AddRange(trendingBooks);
            allBooks.AddRange(newlyAddedBooks);
            allBooks.AddRange(recommendedBooks);

            // Build category book cards
            var activeCategories = categories.Where(c => c.IsActive).Take(5).ToList();
            var topCategoryIds   = activeCategories.Select(c => c.Id).ToList();
            var topBooksForCategories = await _bookRepo.GetTopBooksByCategoriesAsync(topCategoryIds, 5, ct);
            allBooks.AddRange(topBooksForCategories);

            // 4. Fetch library statuses for all books in one batch
            var libraryStatuses = new Dictionary<int, Domain.Entities.UserFavoriteBook.ReadingStatus>();
            if (currentUserId.HasValue)
            {
                var reader = await _readerRepo.GetByUserIdAsync(currentUserId.Value, ct);
                if (reader != null)
                {
                    var allBookIds = allBooks.Select(b => b.Id).Distinct().ToList();
                    libraryStatuses = await _favRepo.GetStatusesForBooksAsync(reader.Id, allBookIds, ct);
                }
            }

            // 5. Build category sections
            var categoryBooksList = new List<CategoryBooksResponse>();
            foreach (var category in activeCategories)
            {
                var booksInCategory = topBooksForCategories.Where(b => b.CategoryId == category.Id).ToList();
                if (booksInCategory.Any())
                {
                    var cards = new List<BookCardResponse>();
                    foreach (var b in booksInCategory)
                        cards.Add(MapToCard(b, tokensPerUSD, libraryStatuses));

                    categoryBooksList.Add(new CategoryBooksResponse(category.Id, category.Name, cards));
                }
            }

            // 6. Build trending / recommended / newly-added card lists
            var trendingList = new List<BookCardResponse>();
            foreach (var b in trendingBooks)
                trendingList.Add(MapToCard(b, tokensPerUSD, libraryStatuses));

            var recommendedList = new List<BookCardResponse>();
            foreach (var b in recommendedBooks)
                recommendedList.Add(MapToCard(b, tokensPerUSD, libraryStatuses));

            var newlyAddedList = new List<BookCardResponse>();
            foreach (var b in newlyAddedBooks)
                newlyAddedList.Add(MapToCard(b, tokensPerUSD, libraryStatuses));

            return new HomePageResponse(
                TrendingBooks:    trendingList,
                RecommendedBooks: recommendedList,
                NewlyAddedBooks:  newlyAddedList,
                Categories:       categoryBooksList
            );
        }

        /// <summary>
        /// Maps a Book entity to the slim card DTO used on the home page.
        /// Price in USD and tokens are mapped, along with the user's library status.
        /// </summary>
        private BookCardResponse MapToCard(
            Domain.Entities.Book.Book book,
            decimal tokensPerUSD,
            Dictionary<int, Domain.Entities.UserFavoriteBook.ReadingStatus> libraryStatuses)
        {
            var priceTokens = book.Price * tokensPerUSD;
            libraryStatuses.TryGetValue(book.Id, out var status);
            Domain.Entities.UserFavoriteBook.ReadingStatus? libraryStatus = libraryStatuses.ContainsKey(book.Id) ? status : null;

            return new BookCardResponse(
                Id:                 book.Id,
                Title:              book.Title,
                AuthorName:         book.AuthorId.HasValue && book.Author?.User is not null ? $"{book.Author.User.FirstName} {book.Author.User.LastName}" : (book.ExternalAuthorName ?? "Unknown"),
                CoverImageUrl:      book.CoverImageUrl,
                PriceUSD:           book.Price,
                PriceTokens:        priceTokens,
                AverageRating:      book.AverageRating,
                LibraryStatus:      libraryStatus
            );
        }
    }
}
