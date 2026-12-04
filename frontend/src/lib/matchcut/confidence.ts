import { getMood } from "@/lib/mock/moods";
import { getTimeBudget } from "@/lib/mock/time-budgets";
import type {
  ConfidenceBand,
  RecommendationContext,
  WatchConfidenceScore,
} from "@/types/matchcut";
import type { MovieSummary } from "@/types/movie";

/**
 * Watch Confidence Score weighting. Taste match dominates (it answers "will
 * I like this"), completion rate is a secondary "will I finish it" signal,
 * and runtime fit is a light contextual nudge - never a hard filter, so a
 * tight time budget narrows the shortlist without ever emptying it.
 *
 * Every input below comes from real CMS data (genres, vote average, runtime) -
 * there is no per-movie mock signals table anymore.
 */
const TASTE_WEIGHT = 0.5;
const COMPLETION_WEIGHT = 0.3;
const RUNTIME_WEIGHT = 0.2;

const BASE_TASTE_SCORE = 60;
const ANY_RUNTIME_FIT = 88;
const GENRE_OVERLAP_BONUS = 4;
const MAX_GENRE_OVERLAP_BONUS = 12;
const MOOD_MATCH_BONUS = 6;
const MOOD_MISMATCH_PENALTY = 8;

const HIGH_CONFIDENCE_THRESHOLD = 80;
const MEDIUM_CONFIDENCE_THRESHOLD = 55;

function clamp(value: number, min = 0, max = 100): number {
  return Math.min(max, Math.max(min, value));
}

function computeRuntimeFit(
  runtimeMinutes: number | null,
  timeId: RecommendationContext["time"],
): number {
  const budget = getTimeBudget(timeId);
  if (budget.targetMinutes === null || runtimeMinutes === null) return ANY_RUNTIME_FIT;

  const deviation = Math.abs(runtimeMinutes - budget.targetMinutes);
  const fit = 100 - (deviation / budget.targetMinutes) * 100;
  return clamp(fit, 20, 100);
}

function computeTasteMatch(
  movie: MovieSummary,
  favoriteGenreIds: string[],
  moodIds: RecommendationContext["moods"],
): number {
  let score = BASE_TASTE_SCORE;
  const movieGenreIds = movie.genres.map((genre) => genre.id);

  const overlap = movieGenreIds.filter((id) =>
    favoriteGenreIds.includes(id),
  ).length;
  score += Math.min(overlap * GENRE_OVERLAP_BONUS, MAX_GENRE_OVERLAP_BONUS);

  if (moodIds.length > 0) {
    const moodGenreSlugs = moodIds.flatMap((moodId) => getMood(moodId).genreSlugs);
    const movieGenreSlugs = movie.genres.map((genre) => genre.slug);
    const matchesMood = movieGenreSlugs.some((slug) => moodGenreSlugs.includes(slug));
    score += matchesMood ? MOOD_MATCH_BONUS : -MOOD_MISMATCH_PENALTY;
  }

  return clamp(score);
}

/** Vote average (0-10) is the best real-world proxy we have for "will I
 * finish this" until per-user watch-completion telemetry exists. */
function computeCompletionProxy(voteAverage: number): number {
  return clamp(voteAverage * 10);
}

function bandFor(overall: number): ConfidenceBand {
  if (overall >= HIGH_CONFIDENCE_THRESHOLD) return "high";
  if (overall >= MEDIUM_CONFIDENCE_THRESHOLD) return "medium";
  return "low";
}

export function computeWatchConfidence(
  movie: MovieSummary,
  context: RecommendationContext,
  favoriteGenreIds: string[],
): WatchConfidenceScore {
  const tasteMatch = Math.round(
    computeTasteMatch(movie, favoriteGenreIds, context.moods),
  );
  const completionRate = Math.round(computeCompletionProxy(movie.voteAverage));
  const runtimeFit = Math.round(
    computeRuntimeFit(movie.runtimeMinutes, context.time),
  );

  const overall = Math.round(
    tasteMatch * TASTE_WEIGHT +
      completionRate * COMPLETION_WEIGHT +
      runtimeFit * RUNTIME_WEIGHT,
  );

  return {
    overall: clamp(overall),
    tasteMatch,
    completionRate,
    runtimeFit,
    band: bandFor(overall),
  };
}
