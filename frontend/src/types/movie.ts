import type { StreamingServiceId } from "./matchcut";

export interface Genre {
  id: string;
  name: string;
  slug: string;
}

export interface CastMember {
  id: string;
  name: string;
  character: string;
  profilePath: string | null;
}

/**
 * The app's internal, camelCase domain model. Every screen and component
 * consumes this shape exclusively - never the raw API DTO shape - so the
 * adapter in lib/adapters/movie.ts is the only place backend field names leak in.
 * Movie ids are backend GUIDs (strings), not TMDb's numeric ids.
 */
export interface Movie {
  id: string;
  slug: string;
  title: string;
  overview: string;
  tagline: string;
  posterPath: string | null;
  backdropPath: string | null;
  releaseYear: number | null;
  genres: Genre[];
  runtimeMinutes: number | null;
  voteAverage: number;
  cast: CastMember[];
  availableOn: StreamingServiceId[];
  /** Content descriptor slugs (e.g. "strong-language") - detail screens only. */
  contentDescriptors: string[];
}

export type MovieSummary = Pick<
  Movie,
  | "id"
  | "slug"
  | "title"
  | "posterPath"
  | "backdropPath"
  | "releaseYear"
  | "genres"
  | "runtimeMinutes"
  | "availableOn"
  | "voteAverage"
>;
