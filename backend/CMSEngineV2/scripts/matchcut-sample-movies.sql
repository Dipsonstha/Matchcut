/* =====================================================================
   Dev/demo content only - a handful of published movies so the app has
   something to render while the real CMS admin screens are used to enter
   the actual catalog. Not part of the idempotent schema/lookup seed.
   ===================================================================== */
USE [matchcut];
GO
SET QUOTED_IDENTIFIER ON;
GO

DECLARE @EnglishId uniqueidentifier = (SELECT LanguageID FROM dbo.Languages WHERE Code = 'en');
DECLARE @PG13 uniqueidentifier = (SELECT AgeRatingID FROM dbo.AgeRatings WHERE Code = 'PG-13');
DECLARE @R uniqueidentifier = (SELECT AgeRatingID FROM dbo.AgeRatings WHERE Code = 'R');

DECLARE @Movies TABLE (Title nvarchar(300), Slug nvarchar(350), Overview nvarchar(max), Tagline nvarchar(500), ReleaseDate date, RuntimeMinutes int, VoteAverage decimal(3,1), AgeRatingID uniqueidentifier, IsFeatured bit, IsTrending bit);
INSERT INTO @Movies VALUES
('Past Lives', 'past-lives', 'Two childhood friends reconnect in New York decades after one of them emigrated from South Korea.', 'Some things are meant to be.', '2023-06-02', 105, 8.1, @PG13, 1, 1),
('Aftersun', 'aftersun', 'A young woman revisits memories of a holiday with her father twenty years earlier.', 'Some memories never fade.', '2022-10-21', 102, 7.6, @R, 0, 1),
('All of Us Strangers', 'all-of-us-strangers', 'A screenwriter drawn back to his childhood home has an encounter that leads to a series of ghostly, emotional reunions.', 'Take my hand.', '2023-12-22', 105, 7.9, @R, 1, 0),
('The Holdovers', 'the-holdovers', 'A curmudgeonly teacher at a New England prep school is forced to remain on campus over the holidays with a troubled student.', 'Get stuck with someone new.', '2023-10-27', 133, 7.9, @R, 1, 1),
('Poor Things', 'poor-things', 'A young woman is brought back to life by an unorthodox scientist and sets out to experience the world for herself.', 'Life isn''t much fun without a little dying.', '2023-12-08', 141, 8.0, @R, 1, 1),
('Everything Everywhere All at Once', 'everything-everywhere-all-at-once', 'An aging Chinese immigrant is swept up into an insane adventure in which she alone can save existence by exploring other universes.', 'The universe is so much bigger than you realize.', '2022-03-25', 140, 7.8, @PG13, 1, 1),
('The Grand Budapest Hotel', 'the-grand-budapest-hotel', 'A writer encounters the owner of an aging high-class hotel, who tells him of his early years serving as a lobby boy.', 'A murderer, a stolen painting, and a lot of fun.', '2014-03-28', 100, 8.1, @R, 0, 0),
('Spirited Away', 'spirited-away', 'During her family''s move to the suburbs, a sullen 10-year-old girl wanders into a world ruled by gods and witches.', 'The tunnel led Chihiro to a mysterious town.', '2001-07-20', 125, 8.5, @PG13, 1, 1),
('Parasite', 'parasite', 'Greed and class discrimination threaten the newly formed symbiotic relationship between the wealthy Park family and the destitute Kim clan.', 'Act like you own the place.', '2019-05-30', 133, 8.5, @R, 1, 1),
('Portrait of a Lady on Fire', 'portrait-of-a-lady-on-fire', 'On an isolated island in Brittany at the end of the eighteenth century, a female painter is obliged to paint a wedding portrait of a young woman.', 'Every love story is a ghost story.', '2019-09-06', 122, 8.1, @R, 0, 1);

DECLARE @MovieID uniqueidentifier, @Title nvarchar(300), @Slug nvarchar(350), @Overview nvarchar(max), @Tagline nvarchar(500), @ReleaseDate date, @RuntimeMinutes int, @VoteAverage decimal(3,1), @AgeRatingID uniqueidentifier, @IsFeatured bit, @IsTrending bit;

DECLARE movie_cursor CURSOR FOR SELECT Title, Slug, Overview, Tagline, ReleaseDate, RuntimeMinutes, VoteAverage, AgeRatingID, IsFeatured, IsTrending FROM @Movies;
OPEN movie_cursor;
FETCH NEXT FROM movie_cursor INTO @Title, @Slug, @Overview, @Tagline, @ReleaseDate, @RuntimeMinutes, @VoteAverage, @AgeRatingID, @IsFeatured, @IsTrending;

WHILE @@FETCH_STATUS = 0
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.Movies WHERE Slug = @Slug)
    BEGIN
        SET @MovieID = NEWID();
        INSERT INTO dbo.Movies (MovieID, Title, Slug, Overview, Tagline, ReleaseDate, RuntimeMinutes, LanguageID, AgeRatingID, VoteAverage, VoteCount, Status, IsFeatured, IsTrending, IsActive, IsDeleted)
        VALUES (@MovieID, @Title, @Slug, @Overview, @Tagline, @ReleaseDate, @RuntimeMinutes, @EnglishId, @AgeRatingID, @VoteAverage, 1200, 'Published', @IsFeatured, @IsTrending, 1, 0);

        -- Attach 1-3 random genres
        INSERT INTO dbo.MovieGenres (MovieID, GenreID)
        SELECT TOP (1 + ABS(CHECKSUM(NEWID())) % 3) @MovieID, GenreID FROM dbo.Genres ORDER BY NEWID();

        -- Attach 1-2 random streaming platforms
        INSERT INTO dbo.MoviePlatforms (MovieID, StreamingPlatformID, DeepLinkUrl)
        SELECT TOP (1 + ABS(CHECKSUM(NEWID())) % 2) @MovieID, StreamingPlatformID, NULL FROM dbo.StreamingPlatforms ORDER BY NEWID();
    END
    FETCH NEXT FROM movie_cursor INTO @Title, @Slug, @Overview, @Tagline, @ReleaseDate, @RuntimeMinutes, @VoteAverage, @AgeRatingID, @IsFeatured, @IsTrending;
END
CLOSE movie_cursor;
DEALLOCATE movie_cursor;
GO
