/* =====================================================================
   Cheerful Holiday - MatchCut lookup data seed
   Idempotent: safe to run multiple times (checks by Slug/Code before insert).
   Mirrors the ids/names already assumed by the frontend mock data so the
   real API returns data the existing UI/components were built against.
   ===================================================================== */
USE [matchcut];
GO
SET QUOTED_IDENTIFIER ON;
GO

/* ---------------- Genres (TMDb-style names, subset used by mock catalog) ---------------- */
;WITH Seed AS (
    SELECT * FROM (VALUES
        ('Action',          'action'),
        ('Adventure',       'adventure'),
        ('Animation',       'animation'),
        ('Comedy',          'comedy'),
        ('Crime',           'crime'),
        ('Drama',           'drama'),
        ('Family',          'family'),
        ('Fantasy',         'fantasy'),
        ('History',         'history'),
        ('Horror',          'horror'),
        ('Music',           'music'),
        ('Mystery',         'mystery'),
        ('Romance',         'romance'),
        ('Science Fiction', 'science-fiction'),
        ('Thriller',        'thriller')
    ) AS v(Name, Slug)
)
INSERT INTO dbo.Genres (Name, Slug)
SELECT s.Name, s.Slug
FROM Seed s
WHERE NOT EXISTS (SELECT 1 FROM dbo.Genres g WHERE g.Slug = s.Slug);
GO

/* ---------------- Languages ---------------- */
;WITH Seed AS (
    SELECT * FROM (VALUES
        ('English',    'en'),
        ('Spanish',    'es'),
        ('French',     'fr'),
        ('Japanese',   'ja'),
        ('Korean',     'ko')
    ) AS v(Name, Code)
)
INSERT INTO dbo.Languages (Name, Code)
SELECT s.Name, s.Code
FROM Seed s
WHERE NOT EXISTS (SELECT 1 FROM dbo.Languages l WHERE l.Code = s.Code);
GO

/* ---------------- Age Ratings (MPAA-style) ---------------- */
;WITH Seed AS (
    SELECT * FROM (VALUES
        ('G',     'General audiences',                 0, 1),
        ('PG',    'Parental guidance suggested',        0, 2),
        ('PG-13', 'Parents strongly cautioned',        13, 3),
        ('R',     'Restricted',                        17, 4),
        ('NC-17', 'Adults only',                       18, 5)
    ) AS v(Code, Description, MinAge, DisplayOrder)
)
INSERT INTO dbo.AgeRatings (Code, Description, MinAge, DisplayOrder)
SELECT s.Code, s.Description, s.MinAge, s.DisplayOrder
FROM Seed s
WHERE NOT EXISTS (SELECT 1 FROM dbo.AgeRatings a WHERE a.Code = s.Code);
GO

/* ---------------- Streaming Platforms (matches src/lib/mock/streaming-services.ts) ---------------- */
;WITH Seed AS (
    SELECT * FROM (VALUES
        ('Netflix',      'netflix',        '#E50914', 1),
        ('Apple TV+',    'apple-tv-plus',  '#FFFFFF', 2),
        ('Max',          'max',            '#4C6FFF', 3),
        ('Disney+',      'disney-plus',    '#113CCF', 4),
        ('Hulu',         'hulu',           '#1CE783', 5),
        ('Prime Video',  'prime-video',    '#00A8E1', 6),
        ('Peacock',      'peacock',        '#12A9A0', 7),
        ('Paramount+',   'paramount-plus', '#0064FF', 8),
        ('MUBI',         'mubi',           '#FFC200', 9)
    ) AS v(Name, Slug, BrandColorHex, DisplayOrder)
)
INSERT INTO dbo.StreamingPlatforms (Name, Slug, BrandColorHex, DisplayOrder)
SELECT s.Name, s.Slug, s.BrandColorHex, s.DisplayOrder
FROM Seed s
WHERE NOT EXISTS (SELECT 1 FROM dbo.StreamingPlatforms p WHERE p.Slug = s.Slug);
GO

/* ---------------- Content Descriptors (matches src/lib/mock/content-descriptors.ts) ---------------- */
;WITH Seed AS (
    SELECT * FROM (VALUES
        ('Intense scenes',  'intense-scenes'),
        ('Strong language', 'strong-language'),
        ('Sexual content',  'sexual-content'),
        ('Substance use',   'substance-use'),
        ('Flashing lights', 'flashing-lights')
    ) AS v(Label, Slug)
)
INSERT INTO dbo.ContentDescriptors (Label, Slug)
SELECT s.Label, s.Slug
FROM Seed s
WHERE NOT EXISTS (SELECT 1 FROM dbo.ContentDescriptors d WHERE d.Slug = s.Slug);
GO
