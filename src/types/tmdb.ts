/**
 * Shapes below mirror TMDb's real REST API responses (snake_case, exact field
 * names) so the mock fixtures in `lib/mock/catalog.ts` can be swapped for a
 * real `fetch("https://api.themoviedb.org/3/...")` call later with zero
 * changes to the adapter, repository, or any UI component.
 */

export interface TMDbGenre {
  id: number;
  name: string;
}

export interface TMDbCastMember {
  id: number;
  name: string;
  character: string;
  profile_path: string | null;
  order: number;
}

/** Shape returned by list endpoints (e.g. /discover/movie, /search/movie). */
export interface TMDbMovieSummary {
  id: number;
  title: string;
  overview: string;
  poster_path: string | null;
  backdrop_path: string | null;
  release_date: string;
  genre_ids: number[];
  vote_average: number;
  vote_count: number;
  original_language: string;
  popularity: number;
  adult: boolean;
}

/** Shape returned by `/movie/{id}?append_to_response=credits`. */
export interface TMDbMovieDetails extends Omit<TMDbMovieSummary, "genre_ids"> {
  genres: TMDbGenre[];
  runtime: number;
  tagline: string;
  status: string;
  credits: {
    cast: TMDbCastMember[];
  };
}
