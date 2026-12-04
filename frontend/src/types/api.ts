/**
 * Shapes returned by the CMSEngineV2 backend's `/api/*` controllers
 * (see backend/CMSEngineV2/CMSEngineV2/Controllers/Api/*.cs). All camelCase -
 * System.Text.Json's default policy on the ASP.NET Core side.
 */

export interface ApiGenre {
  id: string;
  name: string;
  slug: string;
}

export interface ApiPlatform {
  id: string;
  name: string;
  slug: string;
  logoUrl: string | null;
  brandColorHex: string | null;
  deepLinkUrl: string | null;
}

export interface ApiCastMember {
  id: string;
  name: string;
  character: string | null;
  photoUrl: string | null;
}

export interface ApiTrailer {
  id: string;
  title: string | null;
  videoUrl: string;
  thumbnailUrl: string | null;
}

export interface ApiMovieSummary {
  id: string;
  title: string;
  slug: string;
  posterImageUrl: string | null;
  backdropImageUrl: string | null;
  releaseYear: number | null;
  runtimeMinutes: number | null;
  voteAverage: number;
  genres: ApiGenre[];
  availableOn: string[];
}

export interface ApiMovieDetail extends ApiMovieSummary {
  overview: string | null;
  tagline: string | null;
  ageRatingCode: string | null;
  languageName: string | null;
  cast: ApiCastMember[];
  platforms: ApiPlatform[];
  contentDescriptors: string[];
  trailers: ApiTrailer[];
  galleryImages: string[];
}

export interface ApiLanguage {
  id: string;
  name: string;
  code: string;
}

export interface ApiAgeRating {
  id: string;
  code: string;
  description: string | null;
  minAge: number | null;
}
