using Application.Abstractions;
using Application.Book.CreateBook;
using Application.Book.DeleteBook;
using Application.Book.GetBookById;
using Application.Book.GetBooks;
using Application.Book.PublishBook;
using Application.Book.UnpublishBook;
using Application.Book.UpdateBook;
using Application.Book.HomePage;
using Application.Book.SearchBooks;
using Application.Category.CreateCategory;
using Application.Category.DeleteCategory;
using Application.Category.GetCategories;
using Application.Category.GetCategoryById;
using Application.Category.UpdateCategory;
using Application.Security;
using Application.User.Create_User;
using Application.User.DeleteUser;
using Application.User.GetUserByID;
using Application.User.GetUsers;
using Application.User.UpdateEmail;
using Application.User.UpdateUser;
using Application.Otp.SendOtp;
using Application.Otp.VerifyOtp;
using Application.Quote.AddQuote;
using Application.Quote.GetBookQuotes;
using Application.Quote.GetMyQuotes;
using Application.Quote.DeleteQuote;
using Application.Notification.GetMyNotifications;
using Application.Notification.MarkAllAsRead;
using Application.PublisherRequest.SubmitRequest;
using Application.PublisherRequest.ReviewRequest;
using Application.PublisherRequest.GetAllRequests;
using Application.Library.AddToLibrary;
using Application.Library.GetMyLibrary;
using Application.Library.RemoveFromLibrary;
using Application.ReadingSession.StartSession;
using Application.ReadingSession.UpdateProgress;
using Application.ReadingSession.GetSessionByBook;
using Application.ReadingSession.GetMySessions;
using Infrastructure.Data;
using Infrastructure.Repos;
using Infrastructure.Security;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddDbContext<ApplicationDbContext>
                (options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));



            // ?? Repository
          
            builder.Services.AddScoped<IAuthorProfileRepository, AuthorProfileRepository>();  
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IPasswordHasher, Infrastructure.Repos.BCryptPasswordHasher>();
            builder.Services.AddScoped<IJwtProvider, JwtProvider>();
            builder.Services.AddScoped<IReaderProfileRepository, ReaderProfileRepository>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<IBookRepository, BookRepository>();
            builder.Services.AddScoped<IOtpRepository, OtpRepository>();
            builder.Services.AddScoped<IEmailService, EmailService>();
            builder.Services.AddScoped<IQuoteRepository, QuoteRepository>();
            builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
            builder.Services.AddScoped<IPublisherRequestRepository, PublisherRequestRepository>();
            builder.Services.AddScoped<IUserFavoriteBookRepository, UserFavoriteBookRepository>();
            builder.Services.AddScoped<IReadingSessionRepository, ReadingSessionRepository>();
            builder.Services.AddScoped<IBookReviewRepository, BookReviewRepository>();
            
            // ??  user Handlers
            builder.Services.AddScoped<CreateUserHandler>();
            builder.Services.AddScoped<Application.User.LoginUser.LoginUserHandler>(); // New Login feature
            builder.Services.AddScoped<DeleteUserHandler>();
            builder.Services.AddScoped<GetUserByIdHandler>();
            builder.Services.AddScoped<GetUsersHandler>();
            builder.Services.AddScoped<UpdateUserEmailHandler>();
            builder.Services.AddScoped<Application.User.GetMe.GetMyProfileHandler>();
            builder.Services.AddScoped<UpdateUserHandler>();

            // ?? Category Handlers
            builder.Services.AddScoped<CreateCategoryHandler>();
            builder.Services.AddScoped<GetCategoriesHandler>();
            builder.Services.AddScoped<GetCategoryByIdHandler>();
            builder.Services.AddScoped<UpdateCategoryHandler>();
            builder.Services.AddScoped<DeleteCategoryHandler>();

            // Book Handlers 🆕
            builder.Services.AddScoped<CreateBookHandler>();
            builder.Services.AddScoped<GetBooksHandler>();
            builder.Services.AddScoped<SearchBooksHandler>();
            builder.Services.AddScoped<GetBookByIdHandler>();
            builder.Services.AddScoped<UpdateBookHandler>();
            builder.Services.AddScoped<PublishBookHandler>();
            builder.Services.AddScoped<UnpublishBookHandler>();
            builder.Services.AddScoped<DeleteBookHandler>();
            builder.Services.AddControllers();
            builder.Services.AddScoped<GetHomePageHandler>();
            builder.Services.AddScoped<SendOtpHandler>();
            builder.Services.AddScoped<VerifyOtpHandler>();

            // 📝 Quote Handlers
            builder.Services.AddScoped<AddQuoteHandler>();
            builder.Services.AddScoped<GetBookQuotesHandler>();
            builder.Services.AddScoped<GetMyQuotesHandler>();
            builder.Services.AddScoped<DeleteQuoteHandler>();

            // 🔔 Notification Handlers
            builder.Services.AddScoped<GetMyNotificationsHandler>();
            builder.Services.AddScoped<MarkAllNotificationsAsReadHandler>();

            // 📋 PublisherRequest Handlers
            builder.Services.AddScoped<SubmitPublisherRequestHandler>();
            builder.Services.AddScoped<ReviewPublisherRequestHandler>();
            builder.Services.AddScoped<GetAllPublisherRequestsHandler>();

            // 📚 Library (Favorites) Handlers
            builder.Services.AddScoped<AddToLibraryHandler>();
            builder.Services.AddScoped<GetMyLibraryHandler>();
            builder.Services.AddScoped<RemoveFromLibraryHandler>();

            // 📖 ReadingSession Handlers
            builder.Services.AddScoped<StartReadingSessionHandler>();
            builder.Services.AddScoped<UpdateProgressHandler>();
            builder.Services.AddScoped<GetSessionByBookHandler>();
            builder.Services.AddScoped<GetMySessionsHandler>();

            // ⭐ Book Review Handlers
            builder.Services.AddScoped<Application.Review.UpsertReview.UpsertBookReviewHandler>();
            builder.Services.AddScoped<Application.Review.GetBookReviews.GetBookReviewsHandler>();
            builder.Services.AddScoped<Application.Review.GetMyBookReview.GetMyBookReviewHandler>();
            builder.Services.AddScoped<Application.Review.DeleteBookReview.DeleteBookReviewHandler>();

            
            // ?? JWT Authentication Setup
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!)),
                        ValidateIssuer = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidateAudience = true,
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Description = "Enter your JWT token in the text input below.\r\n\r\nExample: \"eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...\""
                });

                c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
                {
                    {
                        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                        {
                            Reference = new Microsoft.OpenApi.Models.OpenApiReference
                            {
                                Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.UseMiddleware<API.Middleware.ExceptionHandlingMiddleware>();
            
            app.UseSwagger();
            app.UseSwaggerUI();

            // app.UseHttpsRedirection();

            app.UseAuthentication(); // Must be placed exactly here before UseAuthorization!
            app.UseAuthorization();

            app.MapControllers();
            app.MapGet("/", () => "API is running successfully");

            app.Run();
        }
    }
}
