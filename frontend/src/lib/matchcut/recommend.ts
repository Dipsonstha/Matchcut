import { computeWatchConfidence } from "@/lib/matchcut/confidence";
import type {
  RecommendationContext,
  StreamingServiceId,
  WatchConfidenceScore,
} from "@/types/matchcut";
import type { MovieSummary } from "@/types/movie";

export interface RecommendedMovie {
  movie: MovieSummary;
  confidence: WatchConfidenceScore;
}

interface GetRecommendationsArgs {
  movies: MovieSummary[];
  context: RecommendationContext;
  subscribedServices: StreamingServiceId[];
  favoriteGenreIds: string[];
  limit?: number;
  /** Movie ids to exclude (e.g. already in the watchlist or just shown). */
  excludeIds?: string[];
}

/**
 * Returns a confidence-ranked shortlist, restricted to titles available on a
 * service the user actually subscribes to (MatchCut's core promise: "we'll
 * only show you what you can actually watch"). Operates on real, already-
 * fetched CMS movies - never a hardcoded catalog.
 */
export function getRecommendations({
  movies,
  context,
  subscribedServices,
  favoriteGenreIds,
  limit = 8,
  excludeIds = [],
}: GetRecommendationsArgs): RecommendedMovie[] {
  const candidates = movies.filter((movie) => {
    if (excludeIds.includes(movie.id)) return false;
    if (subscribedServices.length === 0) return true;
    return movie.availableOn.some((service) =>
      subscribedServices.includes(service),
    );
  });

  return candidates
    .map((movie) => ({
      movie,
      confidence: computeWatchConfidence(movie, context, favoriteGenreIds),
    }))
    .filter((entry) => entry.confidence.band !== "low")
    .sort((a, b) => b.confidence.overall - a.confidence.overall)
    .slice(0, limit);
}
