/* =====================================================================
   Cheerful Holiday - MatchCut movie module schema migration
   Idempotent: safe to run multiple times.
   Adds all MatchCut tables and extends the reusable BannerContent table.
   ===================================================================== */
USE [matchcut];
GO
SET QUOTED_IDENTIFIER ON;
GO

/* ---------------- Genres ---------------- */
IF OBJECT_ID('dbo.Genres', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Genres (
        GenreID      uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        Name         nvarchar(100)    NOT NULL,
        Slug         nvarchar(120)    NOT NULL,
        DisplayOrder int              NOT NULL DEFAULT 0,
        IsActive     bit              NOT NULL DEFAULT 1,
        IsDeleted    bit              NOT NULL DEFAULT 0,
        AddedOn      datetime         NULL,
        AddedBy      uniqueidentifier NULL,
        UpdatedOn    datetime         NULL,
        UpdatedBy    uniqueidentifier NULL,
        DeletedOn    datetime         NULL,
        DeletedBy    uniqueidentifier NULL
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Genres_Slug')
    CREATE UNIQUE INDEX UX_Genres_Slug ON dbo.Genres(Slug) WHERE IsDeleted = 0;
GO

/* ---------------- Languages ---------------- */
IF OBJECT_ID('dbo.Languages', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Languages (
        LanguageID uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        Name       nvarchar(100)    NOT NULL,
        Code       nvarchar(10)     NOT NULL,   -- ISO 639-1, e.g. "en"
        IsActive   bit              NOT NULL DEFAULT 1,
        IsDeleted  bit              NOT NULL DEFAULT 0,
        AddedOn    datetime         NULL,
        AddedBy    uniqueidentifier NULL,
        UpdatedOn  datetime         NULL,
        UpdatedBy  uniqueidentifier NULL,
        DeletedOn  datetime         NULL,
        DeletedBy  uniqueidentifier NULL
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Languages_Code')
    CREATE UNIQUE INDEX UX_Languages_Code ON dbo.Languages(Code) WHERE IsDeleted = 0;
GO

/* ---------------- Age Ratings ---------------- */
IF OBJECT_ID('dbo.AgeRatings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AgeRatings (
        AgeRatingID  uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        Code         nvarchar(20)     NOT NULL,   -- e.g. "PG-13"
        Description  nvarchar(300)    NULL,
        MinAge       int              NULL,
        DisplayOrder int              NOT NULL DEFAULT 0,
        IsActive     bit              NOT NULL DEFAULT 1,
        IsDeleted    bit              NOT NULL DEFAULT 0,
        AddedOn      datetime         NULL,
        AddedBy      uniqueidentifier NULL,
        UpdatedOn    datetime         NULL,
        UpdatedBy    uniqueidentifier NULL,
        DeletedOn    datetime         NULL,
        DeletedBy    uniqueidentifier NULL
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_AgeRatings_Code')
    CREATE UNIQUE INDEX UX_AgeRatings_Code ON dbo.AgeRatings(Code) WHERE IsDeleted = 0;
GO

/* ---------------- Streaming Platforms ---------------- */
IF OBJECT_ID('dbo.StreamingPlatforms', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.StreamingPlatforms (
        StreamingPlatformID uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        Name                nvarchar(100)    NOT NULL,
        Slug                nvarchar(120)    NOT NULL,
        LogoUrl             nvarchar(500)    NULL,
        BrandColorHex       nvarchar(20)     NULL,
        DisplayOrder        int              NOT NULL DEFAULT 0,
        IsActive            bit              NOT NULL DEFAULT 1,
        IsDeleted           bit              NOT NULL DEFAULT 0,
        AddedOn             datetime         NULL,
        AddedBy             uniqueidentifier NULL,
        UpdatedOn           datetime         NULL,
        UpdatedBy           uniqueidentifier NULL,
        DeletedOn           datetime         NULL,
        DeletedBy           uniqueidentifier NULL
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_StreamingPlatforms_Slug')
    CREATE UNIQUE INDEX UX_StreamingPlatforms_Slug ON dbo.StreamingPlatforms(Slug) WHERE IsDeleted = 0;
GO

/* ---------------- Movie Categories (curatorial groupings, distinct from Genre) ---------------- */
IF OBJECT_ID('dbo.MovieCategories', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovieCategories (
        MovieCategoryID uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        Name            nvarchar(150)    NOT NULL,
        Slug            nvarchar(180)    NOT NULL,
        Description     nvarchar(500)    NULL,
        DisplayOrder    int              NOT NULL DEFAULT 0,
        IsActive        bit              NOT NULL DEFAULT 1,
        IsDeleted       bit              NOT NULL DEFAULT 0,
        AddedOn         datetime         NULL,
        AddedBy         uniqueidentifier NULL,
        UpdatedOn       datetime         NULL,
        UpdatedBy       uniqueidentifier NULL,
        DeletedOn       datetime         NULL,
        DeletedBy       uniqueidentifier NULL
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_MovieCategories_Slug')
    CREATE UNIQUE INDEX UX_MovieCategories_Slug ON dbo.MovieCategories(Slug) WHERE IsDeleted = 0;
GO

/* ---------------- Content Descriptors (intense scenes, strong language, etc.) ---------------- */
IF OBJECT_ID('dbo.ContentDescriptors', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ContentDescriptors (
        ContentDescriptorID uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        Label               nvarchar(150)    NOT NULL,
        Slug                nvarchar(180)    NOT NULL,
        IsActive            bit              NOT NULL DEFAULT 1,
        IsDeleted           bit              NOT NULL DEFAULT 0,
        AddedOn             datetime         NULL,
        AddedBy             uniqueidentifier NULL,
        UpdatedOn           datetime         NULL,
        UpdatedBy           uniqueidentifier NULL,
        DeletedOn           datetime         NULL,
        DeletedBy           uniqueidentifier NULL
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_ContentDescriptors_Slug')
    CREATE UNIQUE INDEX UX_ContentDescriptors_Slug ON dbo.ContentDescriptors(Slug) WHERE IsDeleted = 0;
GO

/* ---------------- Cast members (people, reusable across movies) ---------------- */
IF OBJECT_ID('dbo.CastMembers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CastMembers (
        CastMemberID uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        Name         nvarchar(200)    NOT NULL,
        PhotoUrl     nvarchar(500)    NULL,
        IsActive     bit              NOT NULL DEFAULT 1,
        IsDeleted    bit              NOT NULL DEFAULT 0,
        AddedOn      datetime         NULL,
        AddedBy      uniqueidentifier NULL,
        UpdatedOn    datetime         NULL,
        UpdatedBy    uniqueidentifier NULL,
        DeletedOn    datetime         NULL,
        DeletedBy    uniqueidentifier NULL
    );
END
GO

/* ---------------- Movies (core entity) ---------------- */
IF OBJECT_ID('dbo.Movies', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Movies (
        MovieID          uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        Title            nvarchar(300)    NOT NULL,
        Slug             nvarchar(350)    NOT NULL,
        Tagline          nvarchar(500)    NULL,
        Overview         nvarchar(max)    NULL,
        ReleaseDate      date             NULL,
        RuntimeMinutes   int              NULL,
        AgeRatingID      uniqueidentifier NULL,
        LanguageID       uniqueidentifier NULL,   -- original language
        PosterImageUrl   nvarchar(500)    NULL,
        BackdropImageUrl nvarchar(500)    NULL,
        VoteAverage      decimal(3,1)     NOT NULL DEFAULT 0,
        VoteCount        int              NOT NULL DEFAULT 0,
        Status           nvarchar(20)     NOT NULL DEFAULT 'Draft',  -- Draft / Published
        IsFeatured       bit              NOT NULL DEFAULT 0,
        IsTrending       bit              NOT NULL DEFAULT 0,
        DisplayOrder     int              NOT NULL DEFAULT 0,
        IsActive         bit              NOT NULL DEFAULT 1,
        IsDeleted        bit              NOT NULL DEFAULT 0,
        AddedOn          datetime         NULL,
        AddedBy          uniqueidentifier NULL,
        UpdatedOn        datetime         NULL,
        UpdatedBy        uniqueidentifier NULL,
        DeletedOn        datetime         NULL,
        DeletedBy        uniqueidentifier NULL,
        CONSTRAINT FK_Movies_AgeRating FOREIGN KEY (AgeRatingID)
            REFERENCES dbo.AgeRatings(AgeRatingID),
        CONSTRAINT FK_Movies_Language FOREIGN KEY (LanguageID)
            REFERENCES dbo.Languages(LanguageID)
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Movies_Slug')
    CREATE UNIQUE INDEX UX_Movies_Slug ON dbo.Movies(Slug) WHERE IsDeleted = 0;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Movies_Status')
    CREATE INDEX IX_Movies_Status ON dbo.Movies(Status) WHERE IsDeleted = 0;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Movies_Featured')
    CREATE INDEX IX_Movies_Featured ON dbo.Movies(IsFeatured) WHERE IsDeleted = 0;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Movies_Trending')
    CREATE INDEX IX_Movies_Trending ON dbo.Movies(IsTrending) WHERE IsDeleted = 0;
GO

/* ---------------- Movie <-> Genre ---------------- */
IF OBJECT_ID('dbo.MovieGenres', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovieGenres (
        MovieID uniqueidentifier NOT NULL,
        GenreID uniqueidentifier NOT NULL,
        CONSTRAINT PK_MovieGenres PRIMARY KEY (MovieID, GenreID),
        CONSTRAINT FK_MovieGenres_Movie FOREIGN KEY (MovieID)
            REFERENCES dbo.Movies(MovieID) ON DELETE CASCADE,
        CONSTRAINT FK_MovieGenres_Genre FOREIGN KEY (GenreID)
            REFERENCES dbo.Genres(GenreID)
    );
END
GO

/* ---------------- Movie <-> Movie Category ---------------- */
IF OBJECT_ID('dbo.MovieCategoryMap', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovieCategoryMap (
        MovieID         uniqueidentifier NOT NULL,
        MovieCategoryID uniqueidentifier NOT NULL,
        CONSTRAINT PK_MovieCategoryMap PRIMARY KEY (MovieID, MovieCategoryID),
        CONSTRAINT FK_MovieCategoryMap_Movie FOREIGN KEY (MovieID)
            REFERENCES dbo.Movies(MovieID) ON DELETE CASCADE,
        CONSTRAINT FK_MovieCategoryMap_Category FOREIGN KEY (MovieCategoryID)
            REFERENCES dbo.MovieCategories(MovieCategoryID)
    );
END
GO

/* ---------------- Movie <-> Streaming Platform (where to watch) ---------------- */
IF OBJECT_ID('dbo.MoviePlatforms', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MoviePlatforms (
        MovieID              uniqueidentifier NOT NULL,
        StreamingPlatformID  uniqueidentifier NOT NULL,
        DeepLinkUrl          nvarchar(500)    NULL,
        CONSTRAINT PK_MoviePlatforms PRIMARY KEY (MovieID, StreamingPlatformID),
        CONSTRAINT FK_MoviePlatforms_Movie FOREIGN KEY (MovieID)
            REFERENCES dbo.Movies(MovieID) ON DELETE CASCADE,
        CONSTRAINT FK_MoviePlatforms_Platform FOREIGN KEY (StreamingPlatformID)
            REFERENCES dbo.StreamingPlatforms(StreamingPlatformID)
    );
END
GO

/* ---------------- Movie <-> Content Descriptor ---------------- */
IF OBJECT_ID('dbo.MovieContentDescriptors', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovieContentDescriptors (
        MovieID             uniqueidentifier NOT NULL,
        ContentDescriptorID uniqueidentifier NOT NULL,
        CONSTRAINT PK_MovieContentDescriptors PRIMARY KEY (MovieID, ContentDescriptorID),
        CONSTRAINT FK_MovieContentDescriptors_Movie FOREIGN KEY (MovieID)
            REFERENCES dbo.Movies(MovieID) ON DELETE CASCADE,
        CONSTRAINT FK_MovieContentDescriptors_Descriptor FOREIGN KEY (ContentDescriptorID)
            REFERENCES dbo.ContentDescriptors(ContentDescriptorID)
    );
END
GO

/* ---------------- Movie <-> Cast ---------------- */
IF OBJECT_ID('dbo.MovieCast', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovieCast (
        MovieID       uniqueidentifier NOT NULL,
        CastMemberID  uniqueidentifier NOT NULL,
        CharacterName nvarchar(200)    NULL,
        DisplayOrder  int              NOT NULL DEFAULT 0,
        CONSTRAINT PK_MovieCast PRIMARY KEY (MovieID, CastMemberID),
        CONSTRAINT FK_MovieCast_Movie FOREIGN KEY (MovieID)
            REFERENCES dbo.Movies(MovieID) ON DELETE CASCADE,
        CONSTRAINT FK_MovieCast_CastMember FOREIGN KEY (CastMemberID)
            REFERENCES dbo.CastMembers(CastMemberID)
    );
END
GO

/* ---------------- Movie Trailers ---------------- */
IF OBJECT_ID('dbo.MovieTrailers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovieTrailers (
        MovieTrailerID uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        MovieID        uniqueidentifier NOT NULL,
        Title          nvarchar(200)    NULL,
        VideoUrl       nvarchar(500)    NOT NULL,
        ThumbnailUrl   nvarchar(500)    NULL,
        DisplayOrder   int              NOT NULL DEFAULT 0,
        IsActive       bit              NOT NULL DEFAULT 1,
        IsDeleted      bit              NOT NULL DEFAULT 0,
        AddedOn        datetime         NULL,
        AddedBy        uniqueidentifier NULL,
        UpdatedOn      datetime         NULL,
        UpdatedBy      uniqueidentifier NULL,
        DeletedOn      datetime         NULL,
        DeletedBy      uniqueidentifier NULL,
        CONSTRAINT FK_MovieTrailers_Movie FOREIGN KEY (MovieID)
            REFERENCES dbo.Movies(MovieID) ON DELETE CASCADE
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_MovieTrailers_Movie')
    CREATE INDEX IX_MovieTrailers_Movie ON dbo.MovieTrailers(MovieID, DisplayOrder);
GO

/* ---------------- Movie Images / Gallery ---------------- */
IF OBJECT_ID('dbo.MovieImages', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovieImages (
        MovieImageID uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        MovieID      uniqueidentifier NOT NULL,
        ImageUrl     nvarchar(500)    NOT NULL,
        Caption      nvarchar(300)    NULL,
        ImageType    nvarchar(20)     NOT NULL DEFAULT 'Gallery',  -- Poster / Backdrop / Gallery
        DisplayOrder int              NOT NULL DEFAULT 0,
        IsActive     bit              NOT NULL DEFAULT 1,
        IsDeleted    bit              NOT NULL DEFAULT 0,
        AddedOn      datetime         NULL,
        AddedBy      uniqueidentifier NULL,
        UpdatedOn    datetime         NULL,
        UpdatedBy    uniqueidentifier NULL,
        DeletedOn    datetime         NULL,
        DeletedBy    uniqueidentifier NULL,
        CONSTRAINT FK_MovieImages_Movie FOREIGN KEY (MovieID)
            REFERENCES dbo.Movies(MovieID) ON DELETE CASCADE
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_MovieImages_Movie')
    CREATE INDEX IX_MovieImages_Movie ON dbo.MovieImages(MovieID, ImageType, DisplayOrder);
GO

/* ---------------- Per-user: Watchlist ---------------- */
IF OBJECT_ID('dbo.UserWatchlist', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserWatchlist (
        UserID  uniqueidentifier NOT NULL,
        MovieID uniqueidentifier NOT NULL,
        AddedOn datetime         NOT NULL DEFAULT GETDATE(),
        CONSTRAINT PK_UserWatchlist PRIMARY KEY (UserID, MovieID),
        CONSTRAINT FK_UserWatchlist_User FOREIGN KEY (UserID)
            REFERENCES dbo.AppUser(UserID),
        CONSTRAINT FK_UserWatchlist_Movie FOREIGN KEY (MovieID)
            REFERENCES dbo.Movies(MovieID) ON DELETE CASCADE
    );
END
GO

/* ---------------- Per-user: Favorites ---------------- */
IF OBJECT_ID('dbo.UserFavorites', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserFavorites (
        UserID  uniqueidentifier NOT NULL,
        MovieID uniqueidentifier NOT NULL,
        AddedOn datetime         NOT NULL DEFAULT GETDATE(),
        CONSTRAINT PK_UserFavorites PRIMARY KEY (UserID, MovieID),
        CONSTRAINT FK_UserFavorites_User FOREIGN KEY (UserID)
            REFERENCES dbo.AppUser(UserID),
        CONSTRAINT FK_UserFavorites_Movie FOREIGN KEY (MovieID)
            REFERENCES dbo.Movies(MovieID) ON DELETE CASCADE
    );
END
GO

/* ---------------- Per-user: Watch Status (Want To Watch / Watching / Completed / Dropped / Rewatching) ---------------- */
IF OBJECT_ID('dbo.UserWatchStatus', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserWatchStatus (
        UserID                     uniqueidentifier NOT NULL,
        MovieID                    uniqueidentifier NOT NULL,
        Status                     nvarchar(20)     NOT NULL DEFAULT 'WantToWatch',  -- WantToWatch / Watching / Completed / Dropped / Rewatching
        ProgressPercentage         decimal(5,2)     NOT NULL DEFAULT 0,
        LastWatchedPositionSeconds int              NOT NULL DEFAULT 0,
        CompletedDate              datetime         NULL,
        UpdatedOn                  datetime         NOT NULL DEFAULT GETDATE(),
        CONSTRAINT PK_UserWatchStatus PRIMARY KEY (UserID, MovieID),
        CONSTRAINT FK_UserWatchStatus_User FOREIGN KEY (UserID)
            REFERENCES dbo.AppUser(UserID),
        CONSTRAINT FK_UserWatchStatus_Movie FOREIGN KEY (MovieID)
            REFERENCES dbo.Movies(MovieID) ON DELETE CASCADE
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_UserWatchStatus_Status')
    CREATE INDEX IX_UserWatchStatus_Status ON dbo.UserWatchStatus(UserID, Status);
GO

/* ---------------- Movie Reviews ---------------- */
IF OBJECT_ID('dbo.MovieReviews', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.MovieReviews (
        ReviewID   uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        UserID     uniqueidentifier NOT NULL,
        MovieID    uniqueidentifier NOT NULL,
        Rating     int              NOT NULL,
        ReviewText nvarchar(max)    NULL,
        IsApproved bit              NOT NULL DEFAULT 0,
        IsActive   bit              NOT NULL DEFAULT 1,
        IsDeleted  bit              NOT NULL DEFAULT 0,
        AddedOn    datetime         NULL,
        AddedBy    uniqueidentifier NULL,
        UpdatedOn  datetime         NULL,
        UpdatedBy  uniqueidentifier NULL,
        DeletedOn  datetime         NULL,
        DeletedBy  uniqueidentifier NULL,
        CONSTRAINT FK_MovieReviews_User FOREIGN KEY (UserID)
            REFERENCES dbo.AppUser(UserID),
        CONSTRAINT FK_MovieReviews_Movie FOREIGN KEY (MovieID)
            REFERENCES dbo.Movies(MovieID) ON DELETE CASCADE
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_MovieReviews_UserMovie')
    CREATE UNIQUE INDEX UX_MovieReviews_UserMovie ON dbo.MovieReviews(UserID, MovieID) WHERE IsDeleted = 0;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_MovieReviews_Movie')
    CREATE INDEX IX_MovieReviews_Movie ON dbo.MovieReviews(MovieID) WHERE IsDeleted = 0;
GO

/* ---------------- Watch History (append-only; powers Recently Viewed) ---------------- */
IF OBJECT_ID('dbo.UserWatchHistory', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserWatchHistory (
        WatchHistoryID uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        UserID         uniqueidentifier NOT NULL,
        MovieID        uniqueidentifier NOT NULL,
        ViewedOn       datetime         NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_UserWatchHistory_User FOREIGN KEY (UserID)
            REFERENCES dbo.AppUser(UserID),
        CONSTRAINT FK_UserWatchHistory_Movie FOREIGN KEY (MovieID)
            REFERENCES dbo.Movies(MovieID) ON DELETE CASCADE
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_UserWatchHistory_UserViewed')
    CREATE INDEX IX_UserWatchHistory_UserViewed ON dbo.UserWatchHistory(UserID, ViewedOn DESC);
GO

/* ---------------- Sponsors ---------------- */
IF OBJECT_ID('dbo.Sponsors', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Sponsors (
        SponsorID         uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        Name              nvarchar(200)    NOT NULL,
        LogoUrl           nvarchar(500)    NULL,
        WebsiteUrl        nvarchar(500)    NULL,
        CTAText           nvarchar(100)    NULL,
        CTAUrl            nvarchar(500)    NULL,
        CampaignStartDate datetime         NULL,
        CampaignEndDate   datetime         NULL,
        DisplayOrder      int              NOT NULL DEFAULT 0,
        IsActive          bit              NOT NULL DEFAULT 1,
        IsDeleted         bit              NOT NULL DEFAULT 0,
        AddedOn           datetime         NULL,
        AddedBy           uniqueidentifier NULL,
        UpdatedOn         datetime         NULL,
        UpdatedBy         uniqueidentifier NULL,
        DeletedOn         datetime         NULL,
        DeletedBy         uniqueidentifier NULL
    );
END
GO

/* ---------------- Sponsored Movies ---------------- */
IF OBJECT_ID('dbo.SponsoredMovies', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SponsoredMovies (
        SponsorID uniqueidentifier NOT NULL,
        MovieID   uniqueidentifier NOT NULL,
        StartDate datetime         NULL,
        EndDate   datetime         NULL,
        CONSTRAINT PK_SponsoredMovies PRIMARY KEY (SponsorID, MovieID),
        CONSTRAINT FK_SponsoredMovies_Sponsor FOREIGN KEY (SponsorID)
            REFERENCES dbo.Sponsors(SponsorID) ON DELETE CASCADE,
        CONSTRAINT FK_SponsoredMovies_Movie FOREIGN KEY (MovieID)
            REFERENCES dbo.Movies(MovieID)
    );
END
GO

/* ---------------- Analytics Events (high-volume append-only log; no soft-delete) ---------------- */
IF OBJECT_ID('dbo.AnalyticsEvents', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AnalyticsEvents (
        EventID      bigint           NOT NULL IDENTITY(1,1) PRIMARY KEY,
        EventType    nvarchar(50)     NOT NULL,  -- MovieView / BannerClick / Search / WatchlistAdd / MovieCompleted / RecommendationClick
        UserID       uniqueidentifier NULL,
        MovieID      uniqueidentifier NULL,
        MetadataJson nvarchar(max)    NULL,
        CreatedOn    datetime         NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_AnalyticsEvents_User FOREIGN KEY (UserID)
            REFERENCES dbo.AppUser(UserID),
        CONSTRAINT FK_AnalyticsEvents_Movie FOREIGN KEY (MovieID)
            REFERENCES dbo.Movies(MovieID)
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AnalyticsEvents_TypeCreated')
    CREATE INDEX IX_AnalyticsEvents_TypeCreated ON dbo.AnalyticsEvents(EventType, CreatedOn);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_AnalyticsEvents_Movie')
    CREATE INDEX IX_AnalyticsEvents_Movie ON dbo.AnalyticsEvents(MovieID);
GO

/* ---------------- Extend reusable BannerContent table for campaigns/CTAs ---------------- */
IF COL_LENGTH('dbo.BannerContent', 'CampaignStartDate') IS NULL
    ALTER TABLE dbo.BannerContent ADD CampaignStartDate datetime NULL;
GO
IF COL_LENGTH('dbo.BannerContent', 'CampaignEndDate') IS NULL
    ALTER TABLE dbo.BannerContent ADD CampaignEndDate datetime NULL;
GO
IF COL_LENGTH('dbo.BannerContent', 'CTAText') IS NULL
    ALTER TABLE dbo.BannerContent ADD CTAText nvarchar(100) NULL;
GO
IF COL_LENGTH('dbo.BannerContent', 'CTAUrl') IS NULL
    ALTER TABLE dbo.BannerContent ADD CTAUrl nvarchar(500) NULL;
GO
