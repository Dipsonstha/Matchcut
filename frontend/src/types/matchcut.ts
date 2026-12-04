/** Concepts original to MatchCut - never part of any TMDb response. */

export type StreamingServiceId =
  | "netflix"
  | "apple-tv-plus"
  | "max"
  | "disney-plus"
  | "hulu"
  | "prime-video"
  | "peacock"
  | "paramount-plus"
  | "mubi";

export interface StreamingService {
  id: StreamingServiceId;
  name: string;
  /** Real brand color, used at low opacity per the design system's ServiceTag rule. */
  brandColor: string;
  /** Short glyph shown in the service tile when no logo asset is loaded. */
  monogram: string;
}

export type ConfidenceBand = "high" | "medium" | "low";

export interface WatchConfidenceScore {
  overall: number;
  tasteMatch: number;
  completionRate: number;
  runtimeFit: number;
  band: ConfidenceBand;
}

export type ContentDescriptorId =
  | "intense-scenes"
  | "strong-language"
  | "sexual-content"
  | "substance-use"
  | "flashing-lights";

export interface ContentDescriptor {
  id: ContentDescriptorId;
  label: string;
}

export type TimeBudgetId = "30min" | "1hr" | "2hr" | "any";

export interface TimeBudgetOption {
  id: TimeBudgetId;
  label: string;
  /** Runtime (minutes) this bucket biases the confidence score toward. */
  targetMinutes: number | null;
}

export type MoodId =
  | "comfort"
  | "emotional"
  | "thriller"
  | "romance"
  | "comedy"
  | "mindbender"
  | "epic";

export interface MoodOption {
  id: MoodId;
  label: string;
  emoji: string;
  /** Genre slugs (matching the backend's Genres.Slug) this mood biases toward. */
  genreSlugs: string[];
}

export interface RecommendationContext {
  time: TimeBudgetId;
  /** Multi-select per spec (checkbox-group semantics); empty = "Surprise me". */
  moods: MoodId[];
}

export interface WatchlistEntry {
  movieId: string;
  addedAt: string;
  /** ISO date the title leaves its service; null = no known expiry. */
  leavingOn: string | null;
}
