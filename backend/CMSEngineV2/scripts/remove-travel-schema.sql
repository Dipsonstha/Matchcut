/* =====================================================================
   Removes the Cheerful Holiday travel demo module entirely: tables,
   admin menu entries, and the TravelSiteSettings row. Rebrands the
   shared "site info" AppSettings row away from Cheerful Holiday text
   (that row is still used admin-wide, so it is reset, not deleted).
   Idempotent: safe to run multiple times.
   ===================================================================== */
USE [matchcut];
GO
SET QUOTED_IDENTIFIER ON;
GO

/* ---------------- Drop travel tables (FK-safe order) ---------------- */
DROP TABLE IF EXISTS dbo.TourItineraryDays;
GO
DROP TABLE IF EXISTS dbo.TourBookings;
GO
DROP TABLE IF EXISTS dbo.TravelFaqs;
GO
DROP TABLE IF EXISTS dbo.TravelInquiries;
GO
DROP TABLE IF EXISTS dbo.TourPackages;
GO
DROP TABLE IF EXISTS dbo.TravelDestinations;
GO
DROP TABLE IF EXISTS dbo.HeroBanners;
GO
DROP TABLE IF EXISTS dbo.Testimonials;
GO
DROP TABLE IF EXISTS dbo.TravelInformation;
GO
DROP TABLE IF EXISTS dbo.NewsletterSubscribers;
GO

/* ---------------- Remove travel-specific settings/menu rows ---------------- */
DELETE FROM dbo.AppSettings WHERE SettingName = 'TravelSiteSettings';
GO
DELETE FROM dbo.AppMenu WHERE MenuUrl LIKE '/travel/%';
GO
DELETE FROM dbo.AppMenu WHERE MenuID IN (
    'A1000000-0000-0000-0000-000000000001', -- "Travel CMS" parent
    'A1000000-0000-0000-0000-000000000002'  -- "Bookings & Leads" parent
);
GO

/* ---------------- Rebrand the shared "site info" row (still used admin-wide) ---------------- */
UPDATE dbo.AppSettings
SET Settings = JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(JSON_MODIFY(
    CAST(Settings AS nvarchar(max)),
    '$.WebsiteName', 'MatchCut'),
    '$.Description', 'MatchCut helps you decide what to watch, across every streaming service you already subscribe to.'),
    '$.Email', 'support@matchcut.app'),
    '$.PhoneNumber', ''),
    '$.Location', ''),
    '$.City', ''),
    '$.Country', ''),
    '$.Logo', '')
WHERE SettingName = 'site info';
GO
