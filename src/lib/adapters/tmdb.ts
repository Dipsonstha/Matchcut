import type { TMDbMovieDetails } from "@/types/tmdb";
import type { CastMember, Movie } from "@/types/movie";

function mapCast(cast: TMDbMovieDetails["credits"]["cast"]): CastMember[] {
  return [...cast]
    .sort((a, b) => a.order - b.order)
    .map((member) => ({
      id: member.id,
      name: member.name,
      character: member.character,
      profilePath: member.profile_path,
    }));
}

/**
 * Converts a raw TMDb API response into the app's internal domain model.
 * `availableOn` isn't part of any TMDb response, so it's joined in by the
 * repository layer rather than produced here.
 */
export function mapTMDbMovieToMovie(
  raw: TMDbMovieDetails,
): Omit<Movie, "availableOn"> {
  return {
    id: raw.id,
    title: raw.title,
    overview: raw.overview,
    tagline: raw.tagline,
    posterPath: raw.poster_path,
    backdropPath: raw.backdrop_path,
    releaseYear: new Date(raw.release_date).getFullYear(),
    genres: raw.genres,
    runtimeMinutes: raw.runtime,
    voteAverage: raw.vote_average,
    cast: mapCast(raw.credits.cast),
  };
}
