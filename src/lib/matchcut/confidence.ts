import type { MovieSignals } from "@/lib/mock/signals";
import { getMood } from "@/lib/mock/moods";
import { getTimeBudget } from "@/lib/mock/time-budgets";
import type {
  ConfidenceBand,
  RecommendationContext,
  WatchConfidenceScore,
} from "@/types/matchcut";
import type { Movie } from "@/types/movie";

/**
 * Watch Confidence Score weighting. Taste match dominates (it answers "will
 * I like this"), completion rate is a secondary "will I finish it" signal,
 * and runtime fit is a light contextual nudge - never a hard filter, so a
 * tight time budget narrows the shortlist without ever emptying it.
 */
const TASTE_WEIGHT = 0.5;
const COMPLETION_WEIGHT = 0.3;
const RUNTIME_WEIGHT = 0.2;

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
  runtimeMinutes: number,
  timeId: RecommendationContext["time"],
): number {
  const budget = getTimeBudget(timeId);
  if (budget.targetMinutes === null) return ANY_RUNTIME_FIT;

  const deviation = Math.abs(runtimeMinutes - budget.targetMinutes);
  const fit = 100 - (deviation / budget.targetMinutes) * 100;
  return clamp(fit, 20, 100);
}

function computeTasteMatch(
  movie: Movie,
  signals: MovieSignals,
  favoriteGenreIds: number[],
  moodIds: RecommendationContext["moods"],
): number {
  let score = signals.baseAffinity;
  const movieGenreIds = movie.genres.map((genre) => genre.id);

  const overlap = movieGenreIds.filter((id) =>
    favoriteGenreIds.includes(id),
  ).length;
  score += Math.min(overlap * GENRE_OVERLAP_BONUS, MAX_GENRE_OVERLAP_BONUS);

  if (moodIds.length > 0) {
    const moodGenreIds = moodIds.flatMap((moodId) => getMood(moodId).genreIds);
    const matchesMood = movieGenreIds.some((id) => moodGenreIds.includes(id));
    score += matchesMood ? MOOD_MATCH_BONUS : -MOOD_MISMATCH_PENALTY;
  }

  return clamp(score);
}

function bandFor(overall: number): ConfidenceBand {
  if (overall >= HIGH_CONFIDENCE_THRESHOLD) return "high";
  if (overall >= MEDIUM_CONFIDENCE_THRESHOLD) return "medium";
  return "low";
}

export function computeWatchConfidence(
  movie: Movie,
  signals: MovieSignals,
  context: RecommendationContext,
  favoriteGenreIds: number[],
): WatchConfidenceScore {
  const tasteMatch = Math.round(
    computeTasteMatch(movie, signals, favoriteGenreIds, context.moods),
  );
  const completionRate = Math.round(clamp(signals.baseCompletionRate));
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
