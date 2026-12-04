"use client";

import { useQuery } from "@tanstack/react-query";

import { mapApiMovieDetail, mapApiMovieSummary } from "@/lib/adapters/movie";
import { apiGet, apiGetPaged } from "@/lib/api/client";
import type { ApiGenre, ApiMovieDetail, ApiMovieSummary, ApiPlatform } from "@/types/api";
import type { Movie, MovieSummary } from "@/types/movie";

export function useMovies(search?: string, pageSize = 40) {
  return useQuery({
    queryKey: ["movies", search ?? ""],
    queryFn: async (): Promise<MovieSummary[]> => {
      const { items } = await apiGetPaged<ApiMovieSummary>("/api/movies", {
        search,
        pageSize,
      });
      return items.map(mapApiMovieSummary);
    },
  });
}

export function useFeaturedMovies(take = 10) {
  return useQuery({
    queryKey: ["movies", "featured", take],
    queryFn: async (): Promise<MovieSummary[]> => {
      const items = await apiGet<ApiMovieSummary[]>("/api/movies/featured", { take });
      return items.map(mapApiMovieSummary);
    },
  });
}

export function useTrendingMovies(take = 10) {
  return useQuery({
    queryKey: ["movies", "trending", take],
    queryFn: async (): Promise<MovieSummary[]> => {
      const items = await apiGet<ApiMovieSummary[]>("/api/movies/trending", { take });
      return items.map(mapApiMovieSummary);
    },
  });
}

export function useMoviesByGenre(genreSlug: string | null, page = 1, pageSize = 40) {
  return useQuery({
    queryKey: ["movies", "by-genre", genreSlug, page],
    queryFn: async (): Promise<MovieSummary[]> => {
      const items = await apiGet<ApiMovieSummary[]>(`/api/movies/by-genre/${genreSlug}`, {
        page,
        pageSize,
      });
      return items.map(mapApiMovieSummary);
    },
    enabled: genreSlug !== null,
  });
}

export function useMovie(slug: string | null) {
  return useQuery({
    queryKey: ["movie", slug],
    queryFn: async (): Promise<Movie> => {
      const dto = await apiGet<ApiMovieDetail>(`/api/movies/${slug}`);
      return mapApiMovieDetail(dto);
    },
    enabled: slug !== null && slug !== "",
  });
}

export function useMoviesByIds(ids: string[]) {
  const key = [...ids].sort().join(",");
  return useQuery({
    queryKey: ["movies", "by-ids", key],
    queryFn: async (): Promise<MovieSummary[]> => {
      const items = await apiGet<ApiMovieSummary[]>("/api/movies/by-ids", { ids: key });
      return items.map(mapApiMovieSummary);
    },
    enabled: ids.length > 0,
  });
}

export function useGenres() {
  return useQuery({
    queryKey: ["genres"],
    queryFn: () => apiGet<ApiGenre[]>("/api/catalog/genres"),
    staleTime: 5 * 60_000,
  });
}

export function usePlatforms() {
  return useQuery({
    queryKey: ["platforms"],
    queryFn: () => apiGet<ApiPlatform[]>("/api/catalog/platforms"),
    staleTime: 5 * 60_000,
  });
}
