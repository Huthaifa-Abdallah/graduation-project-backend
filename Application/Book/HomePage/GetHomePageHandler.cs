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

        public GetHomePageHandler(IBookRepository bookRepo, ICategoryRepository categoryRepo)
        {
            _bookRepo = bookRepo;
            _categoryRepo = categoryRepo;
        }

        public async Task<HomePageResponse> Handle(CancellationToken ct)
        {
            // 1. جلب البيانات بالتتابع (Sequentially) لتجنب مشكلة الـ DbContext Threading 🚀
            var trendingBooks = await _bookRepo.GetTrendingBooksAsync(10, ct);
            var newlyAddedBooks = await _bookRepo.GetNewlyAddedBooksAsync(7, 10, ct);
            var recommendedBooks = await _bookRepo.GetRecommendedBooksAsync(10, ct);
            var categories = await _categoryRepo.GetAllAsync(true, ct);

            // 2. معالجة بيانات الأقسام (بنجيب أعلى 5 أقسام، ولكل قسم بنجيب أعلى 5 كتب)
            var activeCategories = categories.Where(c => c.IsActive).Take(5).ToList();
            var categoryBooksList = new List<CategoryBooksResponse>();

            if (activeCategories.Any())
            {
                var topCategoriesIds = activeCategories.Select(c => c.Id).ToList();
                
                // جلب كل الكتب للأقسام المطلوبة دفعة واحدة (حل مشكلة N+1 Query)
                var topBooksForCategories = await _bookRepo.GetTopBooksByCategoriesAsync(topCategoriesIds, 5, ct);

                foreach (var category in activeCategories)
                {
                    var booksInCategory = topBooksForCategories.Where(b => b.CategoryId == category.Id).ToList();
                    
                    if (booksInCategory.Any())
                    {
                        var topBooks = booksInCategory.Select(MapToResponse).ToList();
                        categoryBooksList.Add(new CategoryBooksResponse(category.Id, category.Name, topBooks));
                    }
                }
            }

            // 3. بناء الرد النهائي
            return new HomePageResponse(
                TrendingBooks: trendingBooks.Select(MapToResponse).ToList(),
                RecommendedBooks: recommendedBooks.Select(MapToResponse).ToList(),
                NewlyAddedBooks: newlyAddedBooks.Select(MapToResponse).ToList(),
                Categories: categoryBooksList
            );
        }

        // Helper Method عشان ما نكرر كود الـ Mapping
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
