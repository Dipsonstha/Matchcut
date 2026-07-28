/* =====================================================================
   Cheerful Holiday - Travel & Tourism schema migration
   Idempotent: safe to run multiple times.
   Adds travel module tables and extends the reusable Gallery table.
   ===================================================================== */
USE [Cheerfulholiday];
GO
SET QUOTED_IDENTIFIER ON;
GO

/* ---------------- Hero Banners ---------------- */
IF OBJECT_ID('dbo.HeroBanners', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HeroBanners (
        BannerID        uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        Title           nvarchar(200)    NOT NULL,
        Subtitle        nvarchar(500)    NULL,
        BackgroundImage nvarchar(500)    NULL,
        CtaText         nvarchar(100)    NULL,
        CtaUrl          nvarchar(500)    NULL,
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

/* ---------------- Destinations ---------------- */
IF OBJECT_ID('dbo.TravelDestinations', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TravelDestinations (
        DestinationID    uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        Name             nvarchar(200)    NOT NULL,
        Slug             nvarchar(250)    NOT NULL,
        Country          nvarchar(100)    NULL,
        Region           nvarchar(150)    NULL,
        ShortDescription nvarchar(1000)   NULL,
        FullDescription  nvarchar(max)    NULL,
        HeroImage        nvarchar(500)    NULL,
        BannerImage      nvarchar(500)    NULL,
        GalleryJson      nvarchar(max)    NULL,   -- JSON array of image paths
        Duration         nvarchar(100)    NULL,   -- e.g. "12-16 Days"
        BestSeason       nvarchar(200)    NULL,
        Difficulty       nvarchar(50)     NULL,   -- Easy / Moderate / Challenging / Strenuous
        Altitude         nvarchar(100)    NULL,   -- e.g. "5,364 m"
        GroupSize        nvarchar(100)    NULL,
        MapEmbed         nvarchar(max)    NULL,   -- Google Maps embed / iframe src
        Included         nvarchar(max)    NULL,   -- one item per line
        Excluded         nvarchar(max)    NULL,
        MetaTitle        nvarchar(200)    NULL,
        MetaDescription  nvarchar(500)    NULL,
        MetaKeywords     nvarchar(500)    NULL,
        CanonicalUrl     nvarchar(500)    NULL,
        OgImage          nvarchar(500)    NULL,
        IsFeatured       bit              NOT NULL DEFAULT 0,
        DisplayOrder     int              NOT NULL DEFAULT 0,
        IsActive         bit              NOT NULL DEFAULT 1,
        IsDeleted        bit              NOT NULL DEFAULT 0,
        AddedOn          datetime         NULL,
        AddedBy          uniqueidentifier NULL,
        UpdatedOn        datetime         NULL,
        UpdatedBy        uniqueidentifier NULL,
        DeletedOn        datetime         NULL,
        DeletedBy        uniqueidentifier NULL
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_TravelDestinations_Slug')
    CREATE UNIQUE INDEX UX_TravelDestinations_Slug ON dbo.TravelDestinations(Slug) WHERE IsDeleted = 0;
GO

/* ---------------- Tour Packages ---------------- */
IF OBJECT_ID('dbo.TourPackages', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TourPackages (
        PackageID       uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        DestinationID   uniqueidentifier NOT NULL,
        Name            nvarchar(200)    NOT NULL,
        Slug            nvarchar(250)    NOT NULL,
        Price           decimal(12,2)    NOT NULL DEFAULT 0,
        DiscountPrice   decimal(12,2)    NULL,
        DurationDays    int              NOT NULL DEFAULT 1,
        MaxPeople       int              NULL,
        Difficulty      nvarchar(50)     NULL,
        Overview        nvarchar(max)    NULL,
        Highlights      nvarchar(max)    NULL,   -- one item per line
        Included        nvarchar(max)    NULL,
        Excluded        nvarchar(max)    NULL,
        GalleryJson     nvarchar(max)    NULL,
        HeroImage       nvarchar(500)    NULL,
        MetaTitle       nvarchar(200)    NULL,
        MetaDescription nvarchar(500)    NULL,
        MetaKeywords    nvarchar(500)    NULL,
        CanonicalUrl    nvarchar(500)    NULL,
        OgImage         nvarchar(500)    NULL,
        IsFeatured      bit              NOT NULL DEFAULT 0,
        IsPopular       bit              NOT NULL DEFAULT 0,
        DisplayOrder    int              NOT NULL DEFAULT 0,
        IsActive        bit              NOT NULL DEFAULT 1,
        IsDeleted       bit              NOT NULL DEFAULT 0,
        AddedOn         datetime         NULL,
        AddedBy         uniqueidentifier NULL,
        UpdatedOn       datetime         NULL,
        UpdatedBy       uniqueidentifier NULL,
        DeletedOn       datetime         NULL,
        DeletedBy       uniqueidentifier NULL,
        CONSTRAINT FK_TourPackages_Destination FOREIGN KEY (DestinationID)
            REFERENCES dbo.TravelDestinations(DestinationID)
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_TourPackages_Slug')
    CREATE UNIQUE INDEX UX_TourPackages_Slug ON dbo.TourPackages(Slug) WHERE IsDeleted = 0;
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_TourPackages_Destination')
    CREATE INDEX IX_TourPackages_Destination ON dbo.TourPackages(DestinationID);
GO

/* ---------------- Itinerary Days ---------------- */
IF OBJECT_ID('dbo.TourItineraryDays', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TourItineraryDays (
        ItineraryDayID uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        PackageID      uniqueidentifier NOT NULL,
        DayNumber      int              NOT NULL DEFAULT 1,
        Title          nvarchar(300)    NOT NULL,
        Description    nvarchar(max)    NULL,
        Meals          nvarchar(200)    NULL,
        Accommodation  nvarchar(300)    NULL,
        Distance       nvarchar(100)    NULL,
        Altitude       nvarchar(100)    NULL,
        ImagesJson     nvarchar(max)    NULL,
        IsActive       bit              NOT NULL DEFAULT 1,
        IsDeleted      bit              NOT NULL DEFAULT 0,
        AddedOn        datetime         NULL,
        AddedBy        uniqueidentifier NULL,
        UpdatedOn      datetime         NULL,
        UpdatedBy      uniqueidentifier NULL,
        DeletedOn      datetime         NULL,
        DeletedBy      uniqueidentifier NULL,
        CONSTRAINT FK_ItineraryDays_Package FOREIGN KEY (PackageID)
            REFERENCES dbo.TourPackages(PackageID) ON DELETE CASCADE
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ItineraryDays_Package')
    CREATE INDEX IX_ItineraryDays_Package ON dbo.TourItineraryDays(PackageID, DayNumber);
GO

/* ---------------- Testimonials ---------------- */
IF OBJECT_ID('dbo.Testimonials', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Testimonials (
        TestimonialID uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        CustomerName  nvarchar(150)    NOT NULL,
        Country       nvarchar(100)    NULL,
        Photo         nvarchar(500)    NULL,
        Rating        int              NOT NULL DEFAULT 5,
        Review        nvarchar(max)    NOT NULL,
        TourName      nvarchar(200)    NULL,
        IsFeatured    bit              NOT NULL DEFAULT 0,
        DisplayOrder  int              NOT NULL DEFAULT 0,
        IsActive      bit              NOT NULL DEFAULT 1,
        IsDeleted     bit              NOT NULL DEFAULT 0,
        AddedOn       datetime         NULL,
        AddedBy       uniqueidentifier NULL,
        UpdatedOn     datetime         NULL,
        UpdatedBy     uniqueidentifier NULL,
        DeletedOn     datetime         NULL,
        DeletedBy     uniqueidentifier NULL
    );
END
GO

/* ---------------- Travel Information ---------------- */
IF OBJECT_ID('dbo.TravelInformation', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TravelInformation (
        InfoID          uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        Title           nvarchar(200)    NOT NULL,
        Slug            nvarchar(250)    NOT NULL,
        Category        nvarchar(50)     NOT NULL,  -- Visa / Weather / PackingList / Currency / TravelTips / Insurance / Permits / EmergencyContact
        Icon            nvarchar(100)    NULL,
        Summary         nvarchar(500)    NULL,
        Content         nvarchar(max)    NULL,
        MetaTitle       nvarchar(200)    NULL,
        MetaDescription nvarchar(500)    NULL,
        MetaKeywords    nvarchar(500)    NULL,
        DisplayOrder    int              NOT NULL DEFAULT 0,
        IsActive        bit              NOT NULL DEFAULT 1,
        IsDeleted       bit              NOT NULL DEFAULT 0,
        AddedOn         datetime         NULL,
        AddedBy         uniqueidentifier NULL,
        UpdatedOn       datetime         NULL,
        UpdatedBy       uniqueidentifier NULL,
        DeletedOn       datetime         NULL,
        DeletedBy      uniqueidentifier  NULL
    );
END
GO

/* ---------------- FAQs (optionally grouped by destination) ---------------- */
IF OBJECT_ID('dbo.TravelFaqs', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TravelFaqs (
        FaqID         uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        DestinationID uniqueidentifier NULL,      -- NULL = general FAQ
        Question      nvarchar(500)    NOT NULL,
        Answer        nvarchar(max)    NOT NULL,
        DisplayOrder  int              NOT NULL DEFAULT 0,
        IsActive      bit              NOT NULL DEFAULT 1,
        IsDeleted     bit              NOT NULL DEFAULT 0,
        AddedOn       datetime         NULL,
        AddedBy       uniqueidentifier NULL,
        UpdatedOn     datetime         NULL,
        UpdatedBy     uniqueidentifier NULL,
        DeletedOn     datetime         NULL,
        DeletedBy     uniqueidentifier NULL,
        CONSTRAINT FK_TravelFaqs_Destination FOREIGN KEY (DestinationID)
            REFERENCES dbo.TravelDestinations(DestinationID)
    );
END
GO

/* ---------------- Bookings ---------------- */
IF OBJECT_ID('dbo.TourBookings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TourBookings (
        BookingID       uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        BookingRef      nvarchar(20)     NOT NULL,
        PackageID       uniqueidentifier NOT NULL,
        FullName        nvarchar(150)    NOT NULL,
        Email           nvarchar(200)    NOT NULL,
        Phone           nvarchar(50)     NULL,
        Country         nvarchar(100)    NULL,
        Travelers       int              NOT NULL DEFAULT 1,
        TravelDate      date             NULL,
        SpecialRequests nvarchar(max)    NULL,
        Status          nvarchar(30)     NOT NULL DEFAULT 'Pending',  -- Pending / Confirmed / Cancelled / Completed
        AdminNotes      nvarchar(max)    NULL,
        IsActive        bit              NOT NULL DEFAULT 1,
        IsDeleted       bit              NOT NULL DEFAULT 0,
        AddedOn         datetime         NULL,
        AddedBy         uniqueidentifier NULL,
        UpdatedOn       datetime         NULL,
        UpdatedBy       uniqueidentifier NULL,
        DeletedOn       datetime         NULL,
        DeletedBy       uniqueidentifier NULL,
        CONSTRAINT FK_TourBookings_Package FOREIGN KEY (PackageID)
            REFERENCES dbo.TourPackages(PackageID)
    );
END
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_TourBookings_Status')
    CREATE INDEX IX_TourBookings_Status ON dbo.TourBookings(Status) WHERE IsDeleted = 0;
GO

/* ---------------- Inquiries (general / destination / package) ---------------- */
IF OBJECT_ID('dbo.TravelInquiries', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TravelInquiries (
        InquiryID     uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        InquiryType   nvarchar(30)     NOT NULL DEFAULT 'General',  -- General / Destination / Package
        DestinationID uniqueidentifier NULL,
        PackageID     uniqueidentifier NULL,
        FullName      nvarchar(150)    NOT NULL,
        Email         nvarchar(200)    NOT NULL,
        Phone         nvarchar(50)     NULL,
        Country       nvarchar(100)    NULL,
        Travelers     int              NULL,
        TravelDate    date             NULL,
        Message       nvarchar(max)    NULL,
        Status        nvarchar(30)     NOT NULL DEFAULT 'New',      -- New / Replied / Closed
        Reply         nvarchar(max)    NULL,
        IsActive      bit              NOT NULL DEFAULT 1,
        IsDeleted     bit              NOT NULL DEFAULT 0,
        AddedOn       datetime         NULL,
        AddedBy       uniqueidentifier NULL,
        UpdatedOn     datetime         NULL,
        UpdatedBy     uniqueidentifier NULL,
        DeletedOn     datetime         NULL,
        DeletedBy     uniqueidentifier NULL
    );
END
GO

/* ---------------- Newsletter ---------------- */
IF OBJECT_ID('dbo.NewsletterSubscribers', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.NewsletterSubscribers (
        SubscriberID uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID(),
        Email        nvarchar(200)    NOT NULL,
        FullName     nvarchar(150)    NULL,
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
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Newsletter_Email')
    CREATE UNIQUE INDEX UX_Newsletter_Email ON dbo.NewsletterSubscribers(Email) WHERE IsDeleted = 0;
GO

/* ---------------- Extend reusable Gallery table ---------------- */
IF COL_LENGTH('dbo.Gallery', 'Category') IS NULL
    ALTER TABLE dbo.Gallery ADD Category nvarchar(100) NULL;
GO
IF COL_LENGTH('dbo.Gallery', 'IsFeatured') IS NULL
    ALTER TABLE dbo.Gallery ADD IsFeatured bit NOT NULL DEFAULT 0;
GO
IF COL_LENGTH('dbo.Gallery', 'DisplayOrder') IS NULL
    ALTER TABLE dbo.Gallery ADD DisplayOrder int NOT NULL DEFAULT 0;
GO
IF COL_LENGTH('dbo.Gallery', 'VideoLink') IS NULL
    ALTER TABLE dbo.Gallery ADD VideoLink nvarchar(500) NULL;
GO
