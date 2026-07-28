import { mapTMDbMovieToMovie } from "@/lib/adapters/tmdb";
import { MOCK_CATALOG } from "@/lib/mock/catalog";
import { MOCK_SIGNALS } from "@/lib/mock/signals";
import { computeWatchConfidence } from "@/lib/matchcut/confidence";
import type {
  RecommendationContext,
  StreamingServiceId,
  WatchConfidenceScore,
} from "@/types/matchcut";
import type { Movie } from "@/types/movie";

/**
 * The full mock catalog, joined from the TMDb-shaped fixtures and the
 * MatchCut-only signals table. This is the one place that will change when
 * the app swaps to the real TMDb API - every function below keeps its
 * signature, so no calling code changes.
 */
const MOVIES: Movie[] = MOCK_CATALOG.map((raw) => {
  const signals = MOCK_SIGNALS[raw.id];
  return {
    ...mapTMDbMovieToMovie(raw),
    availableOn: signals.availableOn,
  };
});

const MOVIE_BY_ID = new Map(MOVIES.map((movie) => [movie.id, movie]));

export function getAllMovies(): Movie[] {
  return MOVIES;
}

export function getMovieById(id: number): Movie | undefined {
  return MOVIE_BY_ID.get(id);
}

export function getMoviesByIds(ids: number[]): Movie[] {
  return ids
    .map((id) => MOVIE_BY_ID.get(id))
    .filter((movie): movie is Movie => movie !== undefined);
}

export interface RecommendedMovie {
  movie: Movie;
  confidence: WatchConfidenceScore;
}

interface GetRecommendationsArgs {
  context: RecommendationContext;
  subscribedServices: StreamingServiceId[];
  favoriteGenreIds: number[];
  limit?: number;
  /** Movie ids to exclude (e.g. already in the watchlist or just shown). */
  excludeIds?: number[];
}

/**
 * Returns a confidence-ranked shortlist, restricted to titles available on a
 * service the user actually subscribes to (MatchCut's core promise: "we'll
 * only show you what you can actually watch").
 */
export function getRecommendations({
  context,
  subscribedServices,
  favoriteGenreIds,
  limit = 8,
  excludeIds = [],
}: GetRecommendationsArgs): RecommendedMovie[] {
  const candidates = MOVIES.filter((movie) => {
    if (excludeIds.includes(movie.id)) return false;
    if (subscribedServices.length === 0) return true;
    return movie.availableOn.some((service) =>
      subscribedServices.includes(service),
    );
  });

  return candidates
    .map((movie) => {
      const signals = MOCK_SIGNALS[movie.id];
      const confidence = computeWatchConfidence(
        movie,
        signals,
        context,
        favoriteGenreIds,
      );
      return { movie, confidence };
    })
    .filter((entry) => entry.confidence.band !== "low")
    .sort((a, b) => b.confidence.overall - a.confidence.overall)
    .slice(0, limit);
}

export function getMovieConfidence(
  movieId: number,
  context: RecommendationContext,
  favoriteGenreIds: number[],
): WatchConfidenceScore | undefined {
  const movie = MOVIE_BY_ID.get(movieId);
  const signals = MOCK_SIGNALS[movieId];
  if (!movie || !signals) return undefined;
  return computeWatchConfidence(movie, signals, context, favoriteGenreIds);
}

export function getContentDescriptorIds(movieId: number) {
  return MOCK_SIGNALS[movieId]?.contentDescriptors ?? [];
}
