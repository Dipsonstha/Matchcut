import type { ApiCastMember, ApiGenre, ApiMovieDetail, ApiMovieSummary } from "@/types/api";
import type { StreamingServiceId } from "@/types/matchcut";
import type { CastMember, Genre, Movie, MovieSummary } from "@/types/movie";

/**
 * The one place backend field names/shapes meet the app's internal domain
 * model. Every screen and component consumes `Movie`/`MovieSummary`
 * exclusively - never the raw API DTO shape - so a backend field rename only
 * ever touches this file.
 */

function mapGenre(genre: ApiGenre): Genre {
  return { id: genre.id, name: genre.name, slug: genre.slug };
}

function mapCastMember(cast: ApiCastMember): CastMember {
  return {
    id: cast.id,
    name: cast.name,
    character: cast.character ?? "",
    profilePath: cast.photoUrl,
  };
}

export function mapApiMovieSummary(dto: ApiMovieSummary): MovieSummary {
  return {
    id: dto.id,
    slug: dto.slug,
    title: dto.title,
    posterPath: dto.posterImageUrl,
    backdropPath: dto.backdropImageUrl,
    releaseYear: dto.releaseYear,
    genres: dto.genres.map(mapGenre),
    runtimeMinutes: dto.runtimeMinutes,
    availableOn: dto.availableOn as StreamingServiceId[],
    voteAverage: dto.voteAverage,
  };
}

export function mapApiMovieDetail(dto: ApiMovieDetail): Movie {
  return {
    id: dto.id,
    slug: dto.slug,
    title: dto.title,
    overview: dto.overview ?? "",
    tagline: dto.tagline ?? "",
    posterPath: dto.posterImageUrl,
    backdropPath: dto.backdropImageUrl,
    releaseYear: dto.releaseYear,
    genres: dto.genres.map(mapGenre),
    runtimeMinutes: dto.runtimeMinutes,
    voteAverage: dto.voteAverage,
    cast: dto.cast.map(mapCastMember),
    availableOn: dto.availableOn as StreamingServiceId[],
    contentDescriptors: dto.contentDescriptors,
  };
}
