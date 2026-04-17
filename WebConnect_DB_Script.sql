IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;

BEGIN TRANSACTION;

CREATE TABLE [Categories] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [Description] nvarchar(500) NULL,
    [IconUrl] nvarchar(300) NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
);

CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY,
    [FirstName] nvarchar(50) NOT NULL,
    [LastName] nvarchar(50) NOT NULL,
    [Email] nvarchar(100) NOT NULL,
    [Role] tinyint NOT NULL,
    [Gender] int NOT NULL,
    [BirthDate] datetime2 NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [PasswordHash] nvarchar(255) NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);

CREATE TABLE [AuthorProfiles] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [Bio] nvarchar(1000) NOT NULL,
    [Website] nvarchar(200) NULL,
    [IsApproved] bit NOT NULL,
    [ApprovedAt] datetime2 NULL,
    [ApprovedByAdminId] int NULL,
    [TotalBooksPublished] int NOT NULL,
    [TotalBooksSubmitted] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_AuthorProfiles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AuthorProfiles_Users_ApprovedByAdminId] FOREIGN KEY ([ApprovedByAdminId]) REFERENCES [Users] ([Id]),
    CONSTRAINT [FK_AuthorProfiles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Notifications] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [Type] tinyint NOT NULL,
    [Title] nvarchar(200) NOT NULL,
    [Message] nvarchar(1000) NOT NULL,
    [IsRead] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Notifications_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [ReaderProfiles] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [TotalReadingTimeMinutes] int NOT NULL,
    [BooksReadCount] int NOT NULL,
    [CurrentStreak] int NOT NULL,
    [LongestStreak] int NOT NULL,
    [LastReadDate] datetime2 NULL,
    [TokenBalance] int NOT NULL,
    [TotalTokensEarned] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_ReaderProfiles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ReaderProfiles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Books] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(200) NOT NULL,
    [Description] nvarchar(2000) NULL,
    [AuthorId] int NOT NULL,
    [CategoryId] int NOT NULL,
    [TotalPages] int NOT NULL,
    [CoverImageUrl] nvarchar(500) NULL,
    [EpubFileUrl] nvarchar(500) NOT NULL,
    [PublishedAt] datetime2 NULL,
    [IsPublished] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ViewCount] int NOT NULL,
    [ReadCount] int NOT NULL,
    CONSTRAINT [PK_Books] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Books_AuthorProfiles_AuthorId] FOREIGN KEY ([AuthorId]) REFERENCES [AuthorProfiles] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Books_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [PublisherRequests] (
    [Id] int NOT NULL IDENTITY,
    [AuthorProfileId] int NOT NULL,
    [ReviewedByAdminId] int NULL,
    [RequestMessage] nvarchar(1000) NOT NULL,
    [Status] tinyint NOT NULL,
    [AdminNotes] nvarchar(500) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ReviewedAt] datetime2 NULL,
    CONSTRAINT [PK_PublisherRequests] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PublisherRequests_AuthorProfiles_AuthorProfileId] FOREIGN KEY ([AuthorProfileId]) REFERENCES [AuthorProfiles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_PublisherRequests_Users_ReviewedByAdminId] FOREIGN KEY ([ReviewedByAdminId]) REFERENCES [Users] ([Id])
);

CREATE TABLE [Quotes] (
    [Id] int NOT NULL IDENTITY,
    [ReaderProfileId] int NOT NULL,
    [BookId] int NOT NULL,
    [Content] nvarchar(1000) NOT NULL,
    [PageNumber] int NOT NULL,
    [IsPublic] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Quotes] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Quotes_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [Books] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Quotes_ReaderProfiles_ReaderProfileId] FOREIGN KEY ([ReaderProfileId]) REFERENCES [ReaderProfiles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [ReadingSessions] (
    [Id] int NOT NULL IDENTITY,
    [ReaderProfileId] int NOT NULL,
    [BookId] int NOT NULL,
    [CurrentPage] int NOT NULL,
    [TotalPages] int NOT NULL,
    [StartedAt] datetime2 NOT NULL,
    [LastReadAt] datetime2 NULL,
    [TotalReadingTimeMinutes] int NOT NULL,
    [IsCompleted] bit NOT NULL,
    CONSTRAINT [PK_ReadingSessions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ReadingSessions_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [Books] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_ReadingSessions_ReaderProfiles_ReaderProfileId] FOREIGN KEY ([ReaderProfileId]) REFERENCES [ReaderProfiles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [UserFavoriteBooks] (
    [ReaderProfileId] int NOT NULL,
    [BookId] int NOT NULL,
    [AddedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_UserFavoriteBooks] PRIMARY KEY ([ReaderProfileId], [BookId]),
    CONSTRAINT [FK_UserFavoriteBooks_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [Books] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserFavoriteBooks_ReaderProfiles_ReaderProfileId] FOREIGN KEY ([ReaderProfileId]) REFERENCES [ReaderProfiles] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_AuthorProfiles_ApprovedByAdminId] ON [AuthorProfiles] ([ApprovedByAdminId]);

CREATE INDEX [IX_AuthorProfiles_IsApproved] ON [AuthorProfiles] ([IsApproved]);

CREATE UNIQUE INDEX [IX_AuthorProfiles_UserId] ON [AuthorProfiles] ([UserId]);

CREATE INDEX [IX_Books_AuthorId] ON [Books] ([AuthorId]);

CREATE INDEX [IX_Books_CategoryId] ON [Books] ([CategoryId]);

CREATE INDEX [IX_Books_IsPublished] ON [Books] ([IsPublished]);

CREATE INDEX [IX_Books_ReadCount] ON [Books] ([ReadCount]);

CREATE INDEX [IX_Books_Title] ON [Books] ([Title]);

CREATE INDEX [IX_Books_ViewCount] ON [Books] ([ViewCount]);

CREATE INDEX [IX_Categories_IsActive] ON [Categories] ([IsActive]);

CREATE UNIQUE INDEX [IX_Categories_Name] ON [Categories] ([Name]);

CREATE INDEX [IX_Notifications_CreatedAt] ON [Notifications] ([CreatedAt]);

CREATE INDEX [IX_Notifications_IsRead] ON [Notifications] ([IsRead]);

CREATE INDEX [IX_Notifications_UserId] ON [Notifications] ([UserId]);

CREATE INDEX [IX_PublisherRequests_AuthorProfileId] ON [PublisherRequests] ([AuthorProfileId]);

CREATE INDEX [IX_PublisherRequests_CreatedAt] ON [PublisherRequests] ([CreatedAt]);

CREATE INDEX [IX_PublisherRequests_ReviewedByAdminId] ON [PublisherRequests] ([ReviewedByAdminId]);

CREATE INDEX [IX_PublisherRequests_Status] ON [PublisherRequests] ([Status]);

CREATE INDEX [IX_Quotes_BookId] ON [Quotes] ([BookId]);

CREATE INDEX [IX_Quotes_CreatedAt] ON [Quotes] ([CreatedAt]);

CREATE INDEX [IX_Quotes_IsPublic] ON [Quotes] ([IsPublic]);

CREATE INDEX [IX_Quotes_ReaderProfileId] ON [Quotes] ([ReaderProfileId]);

CREATE INDEX [IX_ReaderProfiles_CurrentStreak] ON [ReaderProfiles] ([CurrentStreak]);

CREATE INDEX [IX_ReaderProfiles_TokenBalance] ON [ReaderProfiles] ([TokenBalance]);

CREATE UNIQUE INDEX [IX_ReaderProfiles_UserId] ON [ReaderProfiles] ([UserId]);

CREATE INDEX [IX_ReadingSessions_BookId] ON [ReadingSessions] ([BookId]);

CREATE INDEX [IX_ReadingSessions_IsCompleted] ON [ReadingSessions] ([IsCompleted]);

CREATE INDEX [IX_ReadingSessions_ReaderProfileId] ON [ReadingSessions] ([ReaderProfileId]);

CREATE INDEX [IX_ReadingSessions_ReaderProfileId_BookId] ON [ReadingSessions] ([ReaderProfileId], [BookId]);

CREATE INDEX [IX_UserFavoriteBooks_AddedAt] ON [UserFavoriteBooks] ([AddedAt]);

CREATE INDEX [IX_UserFavoriteBooks_BookId] ON [UserFavoriteBooks] ([BookId]);

CREATE INDEX [IX_UserFavoriteBooks_ReaderProfileId] ON [UserFavoriteBooks] ([ReaderProfileId]);

CREATE INDEX [IX_Users_CreatedAt] ON [Users] ([CreatedAt]);

CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);

CREATE INDEX [IX_Users_IsActive] ON [Users] ([IsActive]);

CREATE INDEX [IX_Users_Role] ON [Users] ([Role]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260315223409_InitialCreate', N'8.0.0');

COMMIT;

BEGIN TRANSACTION;

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Users]') AND [c].[name] = N'IsActive');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [Users] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [Users] ADD DEFAULT CAST(1 AS bit) FOR [IsActive];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260324205052_SetIsActiveDefaultTrue', N'8.0.0');

COMMIT;

BEGIN TRANSACTION;

ALTER TABLE [Users] ADD [IsEmailVerified] bit NOT NULL DEFAULT CAST(0 AS bit);

CREATE TABLE [OtpCodes] (
    [Id] int NOT NULL IDENTITY,
    [Email] nvarchar(150) NOT NULL,
    [Code] varchar(10) NOT NULL,
    [Purpose] tinyint NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ExpiresAt] datetime2 NOT NULL,
    [IsUsed] bit NOT NULL DEFAULT CAST(0 AS bit),
    [NewEmail] nvarchar(150) NULL,
    CONSTRAINT [PK_OtpCodes] PRIMARY KEY ([Id])
);

CREATE INDEX [IX_OtpCodes_Email_Purpose_IsUsed] ON [OtpCodes] ([Email], [Purpose], [IsUsed]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260327081541_AddOtpInfrastructure', N'8.0.0');

COMMIT;

BEGIN TRANSACTION;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260327163616_AddQuotesNotificationsPublisherRequests', N'8.0.0');

COMMIT;

BEGIN TRANSACTION;

ALTER TABLE [Books] ADD [AverageRating] decimal(3,2) NOT NULL DEFAULT 0.0;

ALTER TABLE [Books] ADD [RatingsCount] int NOT NULL DEFAULT 0;

CREATE TABLE [BookReviews] (
    [Id] int NOT NULL IDENTITY,
    [ReaderProfileId] int NOT NULL,
    [BookId] int NOT NULL,
    [Rating] decimal(2,1) NOT NULL,
    [ReviewText] nvarchar(1000) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_BookReviews] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_BookReviews_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [Books] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_BookReviews_ReaderProfiles_ReaderProfileId] FOREIGN KEY ([ReaderProfileId]) REFERENCES [ReaderProfiles] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_Books_AverageRating] ON [Books] ([AverageRating]);

CREATE INDEX [IX_BookReviews_BookId] ON [BookReviews] ([BookId]);

CREATE UNIQUE INDEX [IX_BookReviews_ReaderProfileId_BookId] ON [BookReviews] ([ReaderProfileId], [BookId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260330183805_AddBookReviewFeature', N'8.0.0');

COMMIT;

BEGIN TRANSACTION;

ALTER TABLE [UserFavoriteBooks] ADD [Status] tinyint NOT NULL DEFAULT CAST(0 AS tinyint);

CREATE INDEX [IX_UserFavoriteBooks_Status] ON [UserFavoriteBooks] ([Status]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260401195914_AddBookshelfStatusToLibrary', N'8.0.0');

COMMIT;

BEGIN TRANSACTION;

ALTER TABLE [Books] ADD [TotalRatingScore] decimal(18,2) NOT NULL DEFAULT 0.0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260401202609_FixBookRatingCalculationDrift', N'8.0.0');

COMMIT;



BEGIN TRANSACTION;

INSERT INTO [Users] ([FirstName], [LastName], [Email], [Role], [Gender], [BirthDate], [CreatedAt], [PasswordHash], [IsActive], [IsEmailVerified])
VALUES (N'Admin', N'User', N'admin@example.com', 0, 0, '2000-01-01', SYSUTCDATETIME(), N'$2a$11$wb4z7SpT4K8uRCdEHGZW8.QZHiwDpLnkv9Upv8cyjtHClQ.X7I6hS', CAST(1 AS bit), CAST(1 AS bit));

COMMIT;


