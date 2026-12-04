"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { Info } from "lucide-react";

import { ConfidenceBadge } from "@/components/matchcut/confidence-badge";
import { MoviePoster } from "@/components/matchcut/movie-poster";
import { ServiceTag } from "@/components/matchcut/service-tag";
import { Skeleton } from "@/components/ui/skeleton";
import { formatGenreNames, formatRuntime } from "@/lib/format";
import { getStreamingService } from "@/lib/mock/streaming-services";
import type { RecommendedMovie } from "@/lib/matchcut/recommend";

interface ResultCardProps {
  recommendation: RecommendedMovie;
}

export function ResultCard({ recommendation }: ResultCardProps) {
  const router = useRouter();
  const [showRationale, setShowRationale] = useState(false);
  const { movie, confidence } = recommendation;
  const primaryServiceId = movie.availableOn[0];
  const primaryService = primaryServiceId
    ? getStreamingService(primaryServiceId)
    : undefined;

  const label = `${movie.title}, ${formatRuntime(movie.runtimeMinutes)}${
    primaryService ? `, on ${primaryService.name}` : ""
  }, ${confidence.overall} percent match`;

  function navigateToDetail() {
    router.push(`/movie/${movie.slug}`);
  }

  return (
    <div className="flex flex-col gap-1.5">
      <div
        role="button"
        tabIndex={0}
        aria-label={label}
        onClick={navigateToDetail}
        onKeyDown={(event) => {
          if (event.key === "Enter" || event.key === " ") {
            event.preventDefault();
            navigateToDetail();
          }
        }}
        className="border-border-subtle bg-surface-1 relative flex h-32 cursor-pointer items-stretch gap-3 rounded-lg border p-3 transition-transform active:scale-[0.98]"
      >
        <MoviePoster
          movieId={movie.id}
          title={movie.title}
          posterPath={movie.posterPath}
          className="h-full w-20 shrink-0 rounded-sm"
          sizes="80px"
        />

        <div className="flex min-w-0 flex-1 flex-col justify-center gap-1.5 pr-16">
          <p className="text-foreground truncate text-[15px] font-semibold">
            {movie.title}
          </p>
          <div className="text-text-secondary flex items-center gap-2 text-xs">
            <span>{formatRuntime(movie.runtimeMinutes)}</span>
            {primaryServiceId ? (
              <ServiceTag serviceId={primaryServiceId} />
            ) : null}
          </div>
          <p className="text-text-secondary truncate text-xs">
            {formatGenreNames(movie.genres)}
          </p>
        </div>

        <div className="absolute top-3 right-3 flex items-center gap-1">
          <ConfidenceBadge score={confidence} />
          <button
            type="button"
            onClick={(event) => {
              event.stopPropagation();
              setShowRationale((value) => !value);
            }}
            aria-label="Why this match"
            aria-expanded={showRationale}
            className="bg-surface-2 text-text-secondary flex size-5 items-center justify-center rounded-full"
          >
            <Info className="size-3" aria-hidden="true" />
          </button>
        </div>
      </div>

      {showRationale ? (
        <p className="bg-surface-2 text-text-secondary rounded-md px-3 py-2 text-xs">
          {confidence.overall}% match to your taste, based on what you&rsquo;ve
          liked before.
        </p>
      ) : null}
    </div>
  );
}

export function ResultCardSkeleton() {
  return (
    <div className="border-border-subtle bg-surface-1 flex h-32 gap-3 rounded-lg border p-3">
      <Skeleton className="h-full w-20 shrink-0 rounded-sm" />
      <div className="flex flex-1 flex-col justify-center gap-2">
        <Skeleton className="h-4 w-3/4" />
        <Skeleton className="h-3 w-1/2" />
        <Skeleton className="h-3 w-2/3" />
      </div>
    </div>
  );
}
