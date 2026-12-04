"use client";

import { useEffect, useMemo } from "react";
import { useRouter } from "next/navigation";
import { motion } from "framer-motion";

import { NavBar } from "@/components/matchcut/nav-bar";
import {
  ResultCard,
  ResultCardSkeleton,
} from "@/components/matchcut/result-card";
import { formatContextSummary } from "@/lib/matchcut/context-summary";
import { getFavoriteGenreIds } from "@/lib/matchcut/taste-profile";
import { getRecommendations } from "@/lib/matchcut/recommend";
import { useMovies, useMoviesByIds } from "@/lib/queries/movies";
import { useRecommendationStore } from "@/store/recommendation-store";
import { useUserStore } from "@/store/user-store";

const SKELETON_COUNT = 5;

export default function ResultsPage() {
  const router = useRouter();
  const time = useRecommendationStore((state) => state.time);
  const moods = useRecommendationStore((state) => state.moods);
  const subscribedServices = useUserStore((state) => state.subscribedServices);
  const favoriteMovieIds = useUserStore((state) => state.favoriteMovieIds);

  useEffect(() => {
    if (!time) {
      router.replace("/home");
    }
  }, [time, router]);

  const moviesQuery = useMovies();
  const favoritesQuery = useMoviesByIds(favoriteMovieIds);

  const isLoading =
    moviesQuery.isLoading || (favoriteMovieIds.length > 0 && favoritesQuery.isLoading);

  const recommendations = useMemo(() => {
    if (!time || !moviesQuery.data) return [];
    const favoriteGenreIds = getFavoriteGenreIds(favoritesQuery.data ?? []);
    return getRecommendations({
      movies: moviesQuery.data,
      context: { time, moods },
      subscribedServices,
      favoriteGenreIds,
    });
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [time, moods, subscribedServices, moviesQuery.data, favoritesQuery.data]);

  if (!time) return null;

  return (
    <div className="flex flex-1 flex-col overflow-hidden">
      <NavBar
        onBack={() => router.back()}
        title={formatContextSummary(time, moods)}
        trailing={
          <button
            type="button"
            onClick={() => router.push("/home")}
            className="text-brand-violet text-sm font-semibold"
          >
            Edit
          </button>
        }
      />

      <div className="mx-auto w-full max-w-6xl flex-1 overflow-y-auto px-5 py-4 lg:px-8">
        {moviesQuery.isError ? (
          <p className="text-text-secondary py-8 text-center text-sm">
            Couldn&rsquo;t load movies right now. Pull to try again.
          </p>
        ) : (
          <div className="grid grid-cols-1 gap-4 md:grid-cols-2 xl:grid-cols-3">
            {isLoading
              ? Array.from({ length: SKELETON_COUNT }).map((_, index) => (
                  <ResultCardSkeleton key={index} />
                ))
              : recommendations.length === 0
                ? (
                    <p className="text-text-secondary col-span-full py-8 text-center text-sm">
                      No great matches yet - try a different mood or time.
                    </p>
                  )
                : recommendations.map((recommendation, index) => (
                    <motion.div
                      key={recommendation.movie.id}
                      initial={{ opacity: 0, y: 8 }}
                      animate={{ opacity: 1, y: 0 }}
                      transition={{
                        duration: 0.25,
                        delay: Math.min(index * 0.03, 0.3),
                      }}
                    >
                      <ResultCard recommendation={recommendation} />
                    </motion.div>
                  ))}
          </div>
        )}
      </div>
    </div>
  );
}
