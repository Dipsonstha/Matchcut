"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { motion } from "framer-motion";

import { NavBar } from "@/components/matchcut/nav-bar";
import { PosterTile } from "@/components/matchcut/poster-tile";
import { ProgressIndicator } from "@/components/matchcut/progress-indicator";
import { Button } from "@/components/ui/button";
import { Skeleton } from "@/components/ui/skeleton";
import { useMovies } from "@/lib/queries/movies";
import { cn } from "@/lib/utils";
import { useUserStore } from "@/store/user-store";

const MIN_FAVORITES = 3;

export default function OnboardingFavoritesPage() {
  const router = useRouter();
  const moviesQuery = useMovies();
  const movies = moviesQuery.data ?? [];
  const hasOnboarded = useUserStore((state) => state.hasOnboarded);
  const favoriteMovieIds = useUserStore((state) => state.favoriteMovieIds);
  const toggleFavoriteMovie = useUserStore(
    (state) => state.toggleFavoriteMovie,
  );
  const completeOnboarding = useUserStore((state) => state.completeOnboarding);
  const [shakeCount, setShakeCount] = useState(0);

  const count = favoriteMovieIds.length;
  const hasEnough = count >= MIN_FAVORITES;

  function handleContinue() {
    if (!hasEnough) {
      setShakeCount((value) => value + 1);
      return;
    }
    completeOnboarding();
    router.push(hasOnboarded ? "/profile" : "/home");
  }

  function handleSkip() {
    completeOnboarding();
    router.push("/home");
  }

  return (
    <div className="flex flex-1 flex-col overflow-hidden">
      <NavBar
        onBack={() =>
          router.push(hasOnboarded ? "/profile" : "/onboarding/services")
        }
        backLabel={hasOnboarded ? "Back to profile" : "Back to services"}
      />

      <div className="flex flex-col gap-6 px-5 pb-2">
        {hasOnboarded ? null : (
          <ProgressIndicator totalSteps={2} currentStep={2} />
        )}
        <div className="flex flex-col gap-2">
          <h1 className="text-foreground text-2xl font-semibold">
            Pick a few you&rsquo;ve loved
          </h1>
          <p className="text-text-secondary text-[15px]">
            3 or more gets you better matches.
          </p>
        </div>
      </div>

      <div className="mx-auto w-full max-w-4xl flex-1 overflow-y-auto px-5 py-4 lg:max-w-5xl lg:px-8">
        <div className="grid grid-cols-3 gap-2 sm:grid-cols-4 md:grid-cols-5 lg:grid-cols-6">
          {moviesQuery.isLoading
            ? Array.from({ length: 12 }).map((_, index) => (
                <Skeleton key={index} className="aspect-[2/3] w-full rounded-md" />
              ))
            : movies.map((movie) => (
                <PosterTile
                  key={movie.id}
                  movie={movie}
                  selected={favoriteMovieIds.includes(movie.id)}
                  onToggle={() => toggleFavoriteMovie(movie.id)}
                />
              ))}
        </div>
      </div>

      <div className="border-border-subtle pb-safe flex flex-col items-center gap-3 border-t px-5 pt-4 pb-5">
        <motion.div
          key={shakeCount}
          animate={shakeCount > 0 ? { x: [0, -4, 4, -4, 4, 0] } : {}}
          transition={{ duration: 0.2 }}
          className="w-full"
        >
          <Button
            type="button"
            onClick={handleContinue}
            className={cn(
              "w-full",
              !hasEnough && "!bg-surface-2 !text-text-disabled",
            )}
          >
            {hasEnough
              ? `${hasOnboarded ? "Save" : "Continue"} (${count} selected)`
              : `Select ${MIN_FAVORITES - count} more`}
          </Button>
        </motion.div>
        {hasOnboarded ? null : (
          <button
            type="button"
            onClick={handleSkip}
            className="text-text-secondary text-xs underline-offset-2 hover:underline"
          >
            Skip for now
          </button>
        )}
      </div>
    </div>
  );
}
