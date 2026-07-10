import type { StreamingServiceId } from "./matchcut";

export interface Genre {
  id: number;
  name: string;
}

export interface CastMember {
  id: number;
  name: string;
  character: string;
  profilePath: string | null;
}

/**
 * The app's internal, camelCase domain model. Every screen and component
 * consumes this shape exclusively - never the raw TMDb shape - so swapping
 * the data source later never touches component code.
 */
export interface Movie {
  id: number;
  title: string;
  overview: string;
  tagline: string;
  posterPath: string | null;
  backdropPath: string | null;
  releaseYear: number;
  genres: Genre[];
  runtimeMinutes: number;
  voteAverage: number;
  cast: CastMember[];
  availableOn: StreamingServiceId[];
}

export type MovieSummary = Pick<
  Movie,
  | "id"
  | "title"
  | "posterPath"
  | "backdropPath"
  | "releaseYear"
  | "genres"
  | "runtimeMinutes"
  | "availableOn"
>;
