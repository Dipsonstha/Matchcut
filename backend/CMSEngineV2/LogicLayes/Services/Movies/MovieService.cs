using Dapper;
using DapperCrud.Data;
using DapperCrud.Extension;
using ModelEntities.CommonEntities;
using ModelEntities.MovieEntities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LogicLayes.Services.Movies
{
    public sealed class MovieService : IMovieService
    {
        public CrudService<GenreInfo> Genres { get; } = new();
        public CrudService<LanguageInfo> Languages { get; } = new();
        public CrudService<AgeRatingInfo> AgeRatings { get; } = new();
        public CrudService<StreamingPlatformInfo> Platforms { get; } = new();
        public CrudService<MovieCategoryInfo> Categories { get; } = new();
        public CrudService<ContentDescriptorInfo> ContentDescriptors { get; } = new();
        public CrudService<CastMemberInfo> CastMembers { get; } = new();
        public CrudService<MovieInfo> Movies { get; } = new();
        public CrudService<MovieTrailerInfo> Trailers { get; } = new();
        public CrudService<MovieImageInfo> Images { get; } = new();

        public string Slugify(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            var slug = value.Trim().ToLowerInvariant();
            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
            slug = Regex.Replace(slug, @"[\s-]+", "-").Trim('-');
            return slug;
        }

        private async Task<string> EnsureUniqueSlugAsync(string table, string keyColumn, string slug, Guid currentId)
        {
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            var candidate = slug;
            var suffix = 1;
            while (await db.ExecuteScalarAsync<int>(
                $"SELECT COUNT(1) FROM {table} WHERE Slug=@slug AND IsDeleted=0 AND {keyColumn}<>@id",
                new { slug = candidate, id = currentId }) > 0)
            {
                candidate = $"{slug}-{++suffix}";
            }
            return candidate;
        }

        public async Task SaveGenreAsync(GenreInfo genre)
        {
            genre.Slug = string.IsNullOrWhiteSpace(genre.Slug) ? Slugify(genre.Name) : Slugify(genre.Slug);
            genre.Slug = await EnsureUniqueSlugAsync("Genres", "GenreID", genre.Slug, genre.GenreID);
            genre.AutoFill();
            if (genre.GenreID == Guid.Empty) await Genres.InsertGuidAsync(genre);
            else await Genres.UpdateAsync(genre);
        }

        public async Task SaveLanguageAsync(LanguageInfo language)
        {
            language.AutoFill();
            if (language.LanguageID == Guid.Empty) await Languages.InsertGuidAsync(language);
            else await Languages.UpdateAsync(language);
        }

        public async Task SaveAgeRatingAsync(AgeRatingInfo ageRating)
        {
            ageRating.AutoFill();
            if (ageRating.AgeRatingID == Guid.Empty) await AgeRatings.InsertGuidAsync(ageRating);
            else await AgeRatings.UpdateAsync(ageRating);
        }

        public async Task SavePlatformAsync(StreamingPlatformInfo platform)
        {
            platform.Slug = string.IsNullOrWhiteSpace(platform.Slug) ? Slugify(platform.Name) : Slugify(platform.Slug);
            platform.Slug = await EnsureUniqueSlugAsync("StreamingPlatforms", "StreamingPlatformID", platform.Slug, platform.StreamingPlatformID);
            platform.AutoFill();
            if (platform.StreamingPlatformID == Guid.Empty) await Platforms.InsertGuidAsync(platform);
            else await Platforms.UpdateAsync(platform);
        }

        public async Task SaveCategoryAsync(MovieCategoryInfo category)
        {
            category.Slug = string.IsNullOrWhiteSpace(category.Slug) ? Slugify(category.Name) : Slugify(category.Slug);
            category.Slug = await EnsureUniqueSlugAsync("MovieCategories", "MovieCategoryID", category.Slug, category.MovieCategoryID);
            category.AutoFill();
            if (category.MovieCategoryID == Guid.Empty) await Categories.InsertGuidAsync(category);
            else await Categories.UpdateAsync(category);
        }

        public async Task SaveContentDescriptorAsync(ContentDescriptorInfo descriptor)
        {
            descriptor.Slug = string.IsNullOrWhiteSpace(descriptor.Slug) ? Slugify(descriptor.Label) : Slugify(descriptor.Slug);
            descriptor.Slug = await EnsureUniqueSlugAsync("ContentDescriptors", "ContentDescriptorID", descriptor.Slug, descriptor.ContentDescriptorID);
            descriptor.AutoFill();
            if (descriptor.ContentDescriptorID == Guid.Empty) await ContentDescriptors.InsertGuidAsync(descriptor);
            else await ContentDescriptors.UpdateAsync(descriptor);
        }

        public async Task SaveCastMemberAsync(CastMemberInfo castMember)
        {
            castMember.AutoFill();
            if (castMember.CastMemberID == Guid.Empty) await CastMembers.InsertGuidAsync(castMember);
            else await CastMembers.UpdateAsync(castMember);
        }

        public async Task<Guid> SaveMovieAsync(
            MovieInfo movie,
            List<Guid> genreIds,
            List<Guid> categoryIds,
            List<Guid> contentDescriptorIds,
            List<MovieCastRow> cast,
            List<MoviePlatformRow> platforms)
        {
            movie.Slug = string.IsNullOrWhiteSpace(movie.Slug) ? Slugify(movie.Title) : Slugify(movie.Slug);
            movie.Slug = await EnsureUniqueSlugAsync("Movies", "MovieID", movie.Slug, movie.MovieID);
            movie.AutoFill();

            var isNew = movie.MovieID == Guid.Empty;
            if (isNew)
            {
                movie.MovieID = Guid.NewGuid();
                await Movies.InsertAsync(movie);
            }
            else
            {
                await Movies.UpdateAsync(movie);
            }

            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            using var tx = await db.BeginTransactionAsync();

            await ReplaceMovieGenresAsync(db, tx, movie.MovieID, genreIds);
            await ReplaceMovieCategoriesAsync(db, tx, movie.MovieID, categoryIds);
            await ReplaceMovieContentDescriptorsAsync(db, tx, movie.MovieID, contentDescriptorIds);
            await ReplaceMovieCastAsync(db, tx, movie.MovieID, cast);
            await ReplaceMoviePlatformsAsync(db, tx, movie.MovieID, platforms);

            await tx.CommitAsync();
            return movie.MovieID;
        }

        private static async Task ReplaceMovieGenresAsync(DbConnection db, IDbTransaction tx, Guid movieId, List<Guid> genreIds)
        {
            await db.ExecuteAsync("DELETE FROM MovieGenres WHERE MovieID=@movieId", new { movieId }, tx);
            if (genreIds == null) return;
            foreach (var genreId in genreIds.Distinct())
                await db.ExecuteAsync("INSERT INTO MovieGenres (MovieID, GenreID) VALUES (@movieId, @genreId)",
                    new { movieId, genreId }, tx);
        }

        private static async Task ReplaceMovieCategoriesAsync(DbConnection db, IDbTransaction tx, Guid movieId, List<Guid> categoryIds)
        {
            await db.ExecuteAsync("DELETE FROM MovieCategoryMap WHERE MovieID=@movieId", new { movieId }, tx);
            if (categoryIds == null) return;
            foreach (var categoryId in categoryIds.Distinct())
                await db.ExecuteAsync("INSERT INTO MovieCategoryMap (MovieID, MovieCategoryID) VALUES (@movieId, @categoryId)",
                    new { movieId, categoryId }, tx);
        }

        private static async Task ReplaceMovieContentDescriptorsAsync(DbConnection db, IDbTransaction tx, Guid movieId, List<Guid> descriptorIds)
        {
            await db.ExecuteAsync("DELETE FROM MovieContentDescriptors WHERE MovieID=@movieId", new { movieId }, tx);
            if (descriptorIds == null) return;
            foreach (var descriptorId in descriptorIds.Distinct())
                await db.ExecuteAsync("INSERT INTO MovieContentDescriptors (MovieID, ContentDescriptorID) VALUES (@movieId, @descriptorId)",
                    new { movieId, descriptorId }, tx);
        }

        private static async Task ReplaceMovieCastAsync(DbConnection db, IDbTransaction tx, Guid movieId, List<MovieCastRow> cast)
        {
            await db.ExecuteAsync("DELETE FROM MovieCast WHERE MovieID=@movieId", new { movieId }, tx);
            if (cast == null) return;
            foreach (var row in cast.Where(c => c.CastMemberID != Guid.Empty))
                await db.ExecuteAsync(
                    "INSERT INTO MovieCast (MovieID, CastMemberID, CharacterName, DisplayOrder) VALUES (@movieId, @CastMemberID, @CharacterName, @DisplayOrder)",
                    new { movieId, row.CastMemberID, row.CharacterName, row.DisplayOrder }, tx);
        }

        private static async Task ReplaceMoviePlatformsAsync(DbConnection db, IDbTransaction tx, Guid movieId, List<MoviePlatformRow> platforms)
        {
            await db.ExecuteAsync("DELETE FROM MoviePlatforms WHERE MovieID=@movieId", new { movieId }, tx);
            if (platforms == null) return;
            foreach (var row in platforms.Where(p => p.StreamingPlatformID != Guid.Empty))
                await db.ExecuteAsync(
                    "INSERT INTO MoviePlatforms (MovieID, StreamingPlatformID, DeepLinkUrl) VALUES (@movieId, @StreamingPlatformID, @DeepLinkUrl)",
                    new { movieId, row.StreamingPlatformID, row.DeepLinkUrl }, tx);
        }

        public async Task SaveTrailerAsync(MovieTrailerInfo trailer)
        {
            trailer.AutoFill();
            if (trailer.MovieTrailerID == Guid.Empty) await Trailers.InsertGuidAsync(trailer);
            else await Trailers.UpdateAsync(trailer);
        }

        public async Task SaveImageAsync(MovieImageInfo image)
        {
            image.AutoFill();
            if (image.MovieImageID == Guid.Empty) await Images.InsertGuidAsync(image);
            else await Images.UpdateAsync(image);
        }

        public async Task DeleteTrailerAsync(Guid movieTrailerId) => await Trailers.DeleteAsync(movieTrailerId);
        public async Task DeleteImageAsync(Guid movieImageId) => await Images.DeleteAsync(movieImageId);

        private static async Task AttachGenresAsync(DbConnection db, List<MovieInfo> movies)
        {
            if (movies.Count == 0) return;
            var ids = movies.Select(m => m.MovieID).ToArray();
            var rows = await db.QueryAsync<(Guid MovieID, Guid GenreID, string Name, string Slug)>(
                @"SELECT mg.MovieID, g.GenreID, g.Name, g.Slug FROM MovieGenres mg
                  JOIN Genres g ON g.GenreID = mg.GenreID
                  WHERE mg.MovieID IN @ids ORDER BY g.DisplayOrder, g.Name",
                new { ids });
            var byMovie = rows.GroupBy(r => r.MovieID).ToDictionary(g => g.Key, g => g.ToList());
            foreach (var movie in movies)
                if (byMovie.TryGetValue(movie.MovieID, out var list))
                    movie.Genres = list.Select(r => new GenreInfo { GenreID = r.GenreID, Name = r.Name, Slug = r.Slug }).ToList();
                else
                    movie.Genres = new List<GenreInfo>();
        }

        private static async Task AttachPlatformsAsync(DbConnection db, List<MovieInfo> movies)
        {
            if (movies.Count == 0) return;
            var ids = movies.Select(m => m.MovieID).ToArray();
            var rows = await db.QueryAsync<(Guid MovieID, Guid StreamingPlatformID, string DeepLinkUrl, string Name, string Slug, string LogoUrl, string BrandColorHex)>(
                @"SELECT mp.MovieID, sp.StreamingPlatformID, mp.DeepLinkUrl, sp.Name, sp.Slug, sp.LogoUrl, sp.BrandColorHex
                  FROM MoviePlatforms mp
                  JOIN StreamingPlatforms sp ON sp.StreamingPlatformID = mp.StreamingPlatformID
                  WHERE mp.MovieID IN @ids",
                new { ids });
            var byMovie = rows.GroupBy(r => r.MovieID).ToDictionary(g => g.Key, g => g.Select(r => new MoviePlatformRow
            {
                StreamingPlatformID = r.StreamingPlatformID,
                DeepLinkUrl = r.DeepLinkUrl,
                Name = r.Name,
                Slug = r.Slug,
                LogoUrl = r.LogoUrl,
                BrandColorHex = r.BrandColorHex,
            }).ToList());
            foreach (var movie in movies)
                movie.Platforms = byMovie.TryGetValue(movie.MovieID, out var list) ? list : new List<MoviePlatformRow>();
        }

        private static async Task AttachDetailRelationsAsync(DbConnection db, MovieInfo movie)
        {
            var list = new List<MovieInfo> { movie };
            await AttachGenresAsync(db, list);
            await AttachPlatformsAsync(db, list);

            movie.Categories = (await db.QueryAsync<MovieCategoryInfo>(
                @"SELECT c.* FROM MovieCategoryMap m JOIN MovieCategories c ON c.MovieCategoryID = m.MovieCategoryID
                  WHERE m.MovieID=@movieId ORDER BY c.DisplayOrder, c.Name",
                new { movieId = movie.MovieID })).ToList();

            movie.ContentDescriptors = (await db.QueryAsync<ContentDescriptorInfo>(
                @"SELECT d.* FROM MovieContentDescriptors m JOIN ContentDescriptors d ON d.ContentDescriptorID = m.ContentDescriptorID
                  WHERE m.MovieID=@movieId",
                new { movieId = movie.MovieID })).ToList();

            movie.Cast = (await db.QueryAsync<MovieCastRow>(
                @"SELECT c.CastMemberID, m.CharacterName, m.DisplayOrder, c.Name, c.PhotoUrl
                  FROM MovieCast m JOIN CastMembers c ON c.CastMemberID = m.CastMemberID
                  WHERE m.MovieID=@movieId ORDER BY m.DisplayOrder",
                new { movieId = movie.MovieID })).ToList();

            movie.Trailers = (await db.QueryAsync<MovieTrailerInfo>(
                "SELECT * FROM MovieTrailers WHERE MovieID=@movieId AND IsDeleted=0 ORDER BY DisplayOrder",
                new { movieId = movie.MovieID })).ToList();

            movie.Images = (await db.QueryAsync<MovieImageInfo>(
                "SELECT * FROM MovieImages WHERE MovieID=@movieId AND IsDeleted=0 ORDER BY ImageType, DisplayOrder",
                new { movieId = movie.MovieID })).ToList();

            if (movie.AgeRatingID.HasValue)
                movie.AgeRatingCode = await db.ExecuteScalarAsync<string>(
                    "SELECT Code FROM AgeRatings WHERE AgeRatingID=@id", new { id = movie.AgeRatingID });
            if (movie.LanguageID.HasValue)
                movie.LanguageName = await db.ExecuteScalarAsync<string>(
                    "SELECT Name FROM Languages WHERE LanguageID=@id", new { id = movie.LanguageID });
        }

        public async Task<MovieInfo> GetMovieDetailsAsync(Guid movieId)
        {
            var movie = await Movies.GetAsync("Where MovieID=@movieId AND IsDeleted=0", new { movieId });
            if (movie == null) return null;
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            await AttachDetailRelationsAsync(db, movie);
            return movie;
        }

        public async Task<MovieInfo> GetMovieDetailsBySlugAsync(string slug)
        {
            var movie = await Movies.GetAsync("Where Slug=@slug AND IsDeleted=0", new { slug });
            if (movie == null) return null;
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            await AttachDetailRelationsAsync(db, movie);
            return movie;
        }

        public async Task<IEnumerable<MovieInfo>> GetMoviesPagedAsync(NewFilterInfo filter, string statusFilter = null)
        {
            var search = string.IsNullOrWhiteSpace(filter.Search) ? null : $"%{filter.Search}%";
            var list = (await Movies.GetListPagedAsync(
                filter.Row, filter.Fetch,
                "Where IsDeleted=0 AND (@search is null OR Title like @search) AND (@status is null OR Status=@status)",
                "DisplayOrder, Title",
                new { search, status = statusFilter })).ToList();
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            await AttachGenresAsync(db, list);
            await AttachPlatformsAsync(db, list);
            return list;
        }

        public async Task<int> GetMoviesCountAsync(NewFilterInfo filter, string statusFilter = null)
        {
            var search = string.IsNullOrWhiteSpace(filter.Search) ? null : $"%{filter.Search}%";
            return await Movies.RecordCountAsync(
                "Where IsDeleted=0 AND (@search is null OR Title like @search) AND (@status is null OR Status=@status)",
                new { search, status = statusFilter });
        }

        public async Task<IEnumerable<MovieInfo>> GetFeaturedMoviesAsync(int take = 10)
        {
            var list = (await Movies.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 AND Status='Published' AND IsFeatured=1 Order by DisplayOrder", null)).Take(take).ToList();
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            await AttachGenresAsync(db, list);
            await AttachPlatformsAsync(db, list);
            return list;
        }

        public async Task<IEnumerable<MovieInfo>> GetTrendingMoviesAsync(int take = 10)
        {
            var list = (await Movies.GetListAsync(
                "Where IsDeleted=0 AND IsActive=1 AND Status='Published' AND IsTrending=1 Order by VoteAverage desc", null)).Take(take).ToList();
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            await AttachGenresAsync(db, list);
            await AttachPlatformsAsync(db, list);
            return list;
        }

        public async Task<IEnumerable<MovieInfo>> GetByGenreSlugAsync(string genreSlug, int row, int fetch)
        {
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            var list = (await db.QueryAsync<MovieInfo>(
                @"SELECT m.* FROM Movies m
                  JOIN MovieGenres mg ON mg.MovieID = m.MovieID
                  JOIN Genres g ON g.GenreID = mg.GenreID
                  WHERE m.IsDeleted=0 AND m.Status='Published' AND g.Slug=@genreSlug
                  ORDER BY m.DisplayOrder, m.Title
                  OFFSET @offset ROWS FETCH NEXT @fetch ROWS ONLY",
                new { genreSlug, offset = Math.Max(0, row - 1) * fetch, fetch })).ToList();
            await AttachGenresAsync(db, list);
            await AttachPlatformsAsync(db, list);
            return list;
        }

        public async Task<IEnumerable<MovieInfo>> GetByIdsAsync(IEnumerable<Guid> movieIds)
        {
            var ids = movieIds?.Distinct().ToArray() ?? Array.Empty<Guid>();
            if (ids.Length == 0) return Enumerable.Empty<MovieInfo>();
            var list = (await Movies.GetListAsync("Where MovieID IN @ids AND IsDeleted=0", new { ids })).ToList();
            using var db = (DbConnection)DbFactoryProvider.GetFactory().GetConnection();
            await db.OpenAsync();
            await AttachGenresAsync(db, list);
            await AttachPlatformsAsync(db, list);
            return list;
        }

        public async Task SoftDeleteMovieAsync(Guid movieId, Guid deletedBy) => await Movies.UpdateAsDeleted(movieId, deletedBy);
    }
}
