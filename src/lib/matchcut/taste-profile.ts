import { getMovieById } from "@/lib/data/movies";

/** Flattens the genres of a user's chosen favorite movies into a taste signal. */
export function getFavoriteGenreIds(favoriteMovieIds: number[]): number[] {
  const genreIds = favoriteMovieIds.flatMap((id) => {
    const movie = getMovieById(id);
    return movie ? movie.genres.map((genre) => genre.id) : [];
  });
  return Array.from(new Set(genreIds));
}
