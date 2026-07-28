"use client";

import { useEffect, useState } from "react";
import { useRouter } from "next/navigation";
import { motion } from "framer-motion";

import { NavBar } from "@/components/matchcut/nav-bar";
import {
  ResultCard,
  ResultCardSkeleton,
} from "@/components/matchcut/result-card";
import { getRecommendations, type RecommendedMovie } from "@/lib/data/movies";
import { formatContextSummary } from "@/lib/matchcut/context-summary";
import { getFavoriteGenreIds } from "@/lib/matchcut/taste-profile";
import { useRecommendationStore } from "@/store/recommendation-store";
import { useUserStore } from "@/store/user-store";

const SKELETON_COUNT = 5;
const SIMULATED_LOAD_MS = 700;

export default function ResultsPage() {
  const router = useRouter();
  const time = useRecommendationStore((state) => state.time);
  const moods = useRecommendationStore((state) => state.moods);
  const subscribedServices = useUserStore((state) => state.subscribedServices);
  const favoriteMovieIds = useUserStore((state) => state.favoriteMovieIds);

  const [isLoading, setIsLoading] = useState(true);
  const [recommendations, setRecommendations] = useState<RecommendedMovie[]>(
    [],
  );

  useEffect(() => {
    if (!time) {
      router.replace("/home");
    }
  }, [time, router]);

  useEffect(() => {
    if (!time) return;

    setIsLoading(true);
    const favoriteGenreIds = getFavoriteGenreIds(favoriteMovieIds);
    const timer = setTimeout(() => {
      setRecommendations(
        getRecommendations({
          context: { time, moods },
          subscribedServices,
          favoriteGenreIds,
        }),
      );
      setIsLoading(false);
    }, SIMULATED_LOAD_MS);

    return () => clearTimeout(timer);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [time]);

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

      <div className="flex-1 overflow-y-auto px-5 py-4">
        <div className="flex flex-col gap-4">
          {isLoading
            ? Array.from({ length: SKELETON_COUNT }).map((_, index) => (
                <ResultCardSkeleton key={index} />
              ))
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
      </div>
    </div>
  );
}
