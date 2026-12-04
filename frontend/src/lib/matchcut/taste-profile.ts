import type { MovieSummary } from "@/types/movie";

/** Flattens the genres of a user's chosen favorite movies into a taste signal. */
export function getFavoriteGenreIds(favoriteMovies: MovieSummary[]): string[] {
  const genreIds = favoriteMovies.flatMap((movie) =>
    movie.genres.map((genre) => genre.id),
  );
  return Array.from(new Set(genreIds));
}
