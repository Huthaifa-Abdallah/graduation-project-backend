using Microsoft.Extensions.DependencyInjection;
using Application.Book.CreateBook;
using Application.Book.GetBooks;
using Application.Book.GetBookById;
using Application.Book.UpdateBook;
using Application.Book.PublishBook;
using Application.Book.UnpublishBook;
using Application.Book.DeleteBook;
using Application.Book.HomePage;
using Application.Book.SearchBooks;
using Application.Author.Dashboard;
using Application.Author.Statistics;
using Application.Category.CreateCategory;
using Application.Category.DeleteCategory;
using Application.Category.GetCategories;
using Application.Category.GetCategoryById;
using Application.Category.UpdateCategory;
using Application.User.Create_User;
using Application.User.DeleteUser;
using Application.User.GetUserByID;
using Application.User.GetUsers;
using Application.User.UpdateEmail;
using Application.User.UpdateUser;
using Application.User.LoginUser;
using Application.User.GetMe;
using Application.User.ForgotPassword;
using Application.User.ResetPassword;
using Application.User.EditProfile;
using Application.User.LogoutUser;
using Application.User.GetReaderProfile;
using Application.Otp.SendOtp;
using Application.Otp.VerifyOtp;
using Application.Quote.AddQuote;
using Application.Quote.GetBookQuotes;
using Application.Quote.GetMyQuotes;
using Application.Quote.DeleteQuote;
using Application.Quote.VoteOnQuote;
using Application.Quote.GetQuotes;
using Application.Quote.GetAuthorQuotes;
using Application.Quote.GetAuthorQuotesStats;
using Application.Notification.GetMyNotifications;
using Application.Notification.MarkAllAsRead;
using Application.Notification.MarkOneAsRead;
using Application.PublisherRequest.SubmitRequest;
using Application.PublisherRequest.ReviewRequest;
using Application.PublisherRequest.GetAllRequests;
using Application.PublisherRequest.GetMyRequests;
using Application.Library.AddToLibrary;
using Application.Library.GetMyLibrary;
using Application.Library.RemoveFromLibrary;
using Application.Library.BuyBook;
using Application.Library.BuyBookWithTokens;
using Application.ReadingSession.StartSession;
using Application.ReadingSession.UpdateProgress;
using Application.ReadingSession.GetSessionByBook;
using Application.ReadingSession.GetMySessions;
using Application.Language.AddLanguage;
using Application.Language.DeleteLanguage;
using Application.Language.GetLanguages;
using Application.Admin.Settings;
using Application.Admin.Users;
using Application.Admin.ReadingSessions;
using Application.Avatar.GetActiveAvatars;
using Application.Admin.Avatars.AddAvatar;
using Application.Admin.Avatars.GetAllAvatars;
using Application.Admin.Avatars.ToggleAvatar;
using Application.Admin.Avatars.DeleteAvatar;
using Application.Discount.CreateDiscount;
using Application.Discount.ReviewDiscount;
using Application.Discount.GetPendingDiscounts;
using Application.Discount.GetMyDiscounts;
using Application.Discount.ApplyTokenDiscount;
using Application.Discount.CancelTokenDiscount;
using Application.Discount.CompleteDiscountPurchase;
using Application.Discount.GetBookDiscount;
using Application.AI.ChatWithOwl;
using Application.Report.GetMyReports;
using Application.Report.GetReportReasons;
using Application.Report.GetReportById;
using Application.Admin.ReportReasons;
using Application.ReaderLevel.CreateReaderLevel;
using Application.ReaderLevel.UpdateReaderLevel;
using Application.ReaderLevel.DeleteReaderLevel;
using Application.ReaderLevel.GetAllReaderLevels;
using Application.ReaderLevel.GetReaderLevelById;
using Application.ReaderLevel.SetDefaultReaderLevel;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // User Handlers
            services.AddScoped<CreateUserHandler>();
            services.AddScoped<DeleteUserHandler>();
            services.AddScoped<GetUserByIdHandler>();
            services.AddScoped<GetUsersHandler>();
            services.AddScoped<UpdateUserEmailHandler>();
            services.AddScoped<GetMyProfileHandler>();
            services.AddScoped<UpdateUserHandler>();
            services.AddScoped<LoginUserHandler>();
            services.AddScoped<ForgotPasswordHandler>();
            services.AddScoped<ResetPasswordHandler>();
            services.AddScoped<EditProfileHandler>();
            services.AddScoped<GetReaderProfileHandler>();
            services.AddScoped<LogoutUserHandler>();

            // Category Handlers
            services.AddScoped<CreateCategoryHandler>();
            services.AddScoped<DeleteCategoryHandler>();
            services.AddScoped<GetCategoriesHandler>();
            services.AddScoped<GetCategoryByIdHandler>();
            services.AddScoped<UpdateCategoryHandler>();

            // Book Handlers
            services.AddScoped<CreateBookHandler>();
            services.AddScoped<GetBooksHandler>();
            services.AddScoped<SearchBooksHandler>();
            services.AddScoped<GetAuthorDashboardHandler>();
            services.AddScoped<GetAuthorBooksHandler>();
            services.AddScoped<GetAuthorStatisticsHandler>();
            services.AddScoped<GetBookByIdHandler>();
            services.AddScoped<UpdateBookHandler>();
            services.AddScoped<PublishBookHandler>();
            services.AddScoped<UnpublishBookHandler>();
            services.AddScoped<DeleteBookHandler>();
            services.AddScoped<GetHomePageHandler>();

            // OTP Handlers
            services.AddScoped<SendOtpHandler>();
            services.AddScoped<VerifyOtpHandler>();

            // Quote Handlers
            services.AddScoped<AddQuoteHandler>();
            services.AddScoped<GetBookQuotesHandler>();
            services.AddScoped<GetMyQuotesHandler>();
            services.AddScoped<DeleteQuoteHandler>();
            services.AddScoped<VoteOnQuoteHandler>();
            services.AddScoped<GetQuotesHandler>();
            services.AddScoped<GetAuthorQuotesHandler>();
            services.AddScoped<GetAuthorQuotesStatsHandler>();

            // Notification Handlers
            services.AddScoped<GetMyNotificationsHandler>();
            services.AddScoped<MarkAllNotificationsAsReadHandler>();
            services.AddScoped<MarkNotificationAsReadHandler>();

            // PublisherRequest Handlers
            services.AddScoped<SubmitPublisherRequestHandler>();
            services.AddScoped<ReviewPublisherRequestHandler>();
            services.AddScoped<GetAllPublisherRequestsHandler>();
            services.AddScoped<GetMyRequestsHandler>();

            // Library (Favorites) Handlers
            services.AddScoped<AddToLibraryHandler>();
            services.AddScoped<GetMyLibraryHandler>();
            services.AddScoped<RemoveFromLibraryHandler>();
            services.AddScoped<BuyBookHandler>();
            services.AddScoped<BuyBookWithTokensHandler>();

            // ReadingSession Handlers
            services.AddScoped<StartReadingSessionHandler>();
            services.AddScoped<UpdateProgressHandler>();
            services.AddScoped<GetSessionByBookHandler>();
            services.AddScoped<GetMySessionsHandler>();

            // Book Review Handlers
            services.AddScoped<Application.Review.UpsertReview.UpsertBookReviewHandler>();
            services.AddScoped<Application.Review.GetBookReviews.GetBookReviewsHandler>();
            services.AddScoped<Application.Review.GetMyBookReview.GetMyBookReviewHandler>();
            services.AddScoped<Application.Review.DeleteBookReview.DeleteBookReviewHandler>();

            // Language Handlers
            services.AddScoped<AddLanguageHandler>();
            services.AddScoped<DeleteLanguageHandler>();
            services.AddScoped<GetLanguagesHandler>();

            // Avatar Handlers
            services.AddScoped<GetActiveAvatarsHandler>();
            services.AddScoped<AddAvatarHandler>();
            services.AddScoped<GetAllAvatarsHandler>();
            services.AddScoped<ToggleAvatarHandler>();
            services.AddScoped<DeleteAvatarHandler>();

            // Report Handlers
            services.AddScoped<Application.Report.SubmitReport.SubmitReportHandler>();
            services.AddScoped<Application.Report.GetReports.GetReportsHandler>();
            services.AddScoped<Application.Report.UpdateReportStatus.UpdateReportStatusHandler>();

            // Dashboard Handlers
            services.AddScoped<Application.Admin.Dashboard.GetAdminDashboardHandler>();

            // Admin Settings Handlers
            services.AddScoped<GetAppSettingsHandler>();
            services.AddScoped<UpdateAppSettingHandler>();

            // Admin Reading Sessions Handlers
            services.AddScoped<GetUserSessionsHandler>();

            // Admin User Handlers
            services.AddScoped<UpdateUserStatusHandler>();

            // PublisherRequest Handlers (Additional)
            services.AddScoped<Application.PublisherRequest.SubmitModification.SubmitModificationHandler>();
            services.AddScoped<Application.PublisherRequest.SubmitRemoval.SubmitRemovalHandler>();

            // Discount Feature Handlers (SRS FEAT-DISCOUNT-001)
            services.AddScoped<CreateDiscountHandler>();
            services.AddScoped<ReviewDiscountHandler>();
            services.AddScoped<GetPendingDiscountsHandler>();
            services.AddScoped<GetMyDiscountsHandler>();
            services.AddScoped<ApplyTokenDiscountHandler>();
            services.AddScoped<CancelTokenDiscountHandler>();
            services.AddScoped<CompleteDiscountPurchaseHandler>();
            services.AddScoped<GetBookDiscountHandler>();

            // AI Chat Handlers
            services.AddScoped<ChatWithOwlHandler>();

            // Report Reason Handlers (public + admin)
            services.AddScoped<GetReportReasonsHandler>();
            services.AddScoped<GetMyReportsHandler>();
            services.AddScoped<GetReportByIdHandler>();
            services.AddScoped<GetAllReasonsHandler>();
            services.AddScoped<AddReasonHandler>();
            services.AddScoped<EditReasonHandler>();
            services.AddScoped<DeleteReasonHandler>();
            services.AddScoped<ToggleReasonHandler>();

            // Book Comments
            services.AddScoped<Application.BookComment.GetBookComments.GetBookCommentsHandler>();
            services.AddScoped<Application.BookComment.SubmitComment.SubmitCommentHandler>();
            services.AddScoped<Application.BookComment.EditComment.EditCommentHandler>();
            services.AddScoped<Application.BookComment.DeleteComment.DeleteCommentHandler>();
            services.AddScoped<Application.BookComment.VoteOnComment.VoteOnCommentHandler>();

            // Reader Level Handlers
            services.AddScoped<CreateReaderLevelHandler>();
            services.AddScoped<UpdateReaderLevelHandler>();
            services.AddScoped<DeleteReaderLevelHandler>();
            services.AddScoped<GetAllReaderLevelsHandler>();
            services.AddScoped<GetReaderLevelByIdHandler>();
            services.AddScoped<SetDefaultReaderLevelHandler>();

            return services;
        }
    }
}
