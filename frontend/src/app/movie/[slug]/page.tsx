"use client";

import { useMemo, useState } from "react";
import { useParams, useRouter } from "next/navigation";
import {
  Bookmark,
  ChevronLeft,
  Eye,
  MessageSquare,
  Heart,
  Share2,
  Wine,
  Zap,
} from "lucide-react";
import type { LucideIcon } from "lucide-react";
import { motion } from "framer-motion";

import { MoviePoster } from "@/components/matchcut/movie-poster";
import { ScoreBreakdown } from "@/components/matchcut/score-breakdown";
import { Avatar } from "@/components/ui/avatar";
import { Button } from "@/components/ui/button";
import { Skeleton } from "@/components/ui/skeleton";
import { formatGenreNames, formatRuntime } from "@/lib/format";
import { getAvatarColor } from "@/lib/matchcut/avatar-color";
import { getFavoriteGenreIds } from "@/lib/matchcut/taste-profile";
import { computeWatchConfidence } from "@/lib/matchcut/confidence";
import { useMovie, useMoviesByIds } from "@/lib/queries/movies";
import { resolveContentDescriptors } from "@/lib/mock/content-descriptors";
import { getStreamingService } from "@/lib/mock/streaming-services";
import { cn } from "@/lib/utils";
import { useReduceMotion } from "@/hooks/use-reduce-motion";
import { useFeedbackStore } from "@/store/feedback-store";
import { useRecommendationStore } from "@/store/recommendation-store";
import { useToastStore } from "@/store/toast-store";
import { useUserStore } from "@/store/user-store";
import { useWatchlistStore } from "@/store/watchlist-store";
import type { ContentDescriptorId } from "@/types/matchcut";

const DESCRIPTOR_ICONS: Record<ContentDescriptorId, LucideIcon> = {
  "intense-scenes": Eye,
  "strong-language": MessageSquare,
  "sexual-content": Heart,
  "substance-use": Wine,
  "flashing-lights": Zap,
};

function isDescriptorId(id: string): id is ContentDescriptorId {
  return id in DESCRIPTOR_ICONS;
}

export default function MovieDetailPage() {
  const params = useParams<{ slug: string }>();
  const router = useRouter();
  const reduceMotion = useReduceMotion();

  const movieQuery = useMovie(params.slug ?? null);
  const movie = movieQuery.data;

  const time = useRecommendationStore((state) => state.time);
  const moods = useRecommendationStore((state) => state.moods);
  const favoriteMovieIds = useUserStore((state) => state.favoriteMovieIds);
  const favoritesQuery = useMoviesByIds(favoriteMovieIds);
  const isSaved = useWatchlistStore((state) =>
    movie ? state.isSaved(movie.id) : false,
  );
  const addToWatchlist = useWatchlistStore((state) => state.add);
  const removeFromWatchlist = useWatchlistStore((state) => state.remove);
  const showToast = useToastStore((state) => state.show);
  const markPendingFeedback = useFeedbackStore(
    (state) => state.markPendingFeedback,
  );

  const [scrolled, setScrolled] = useState(false);
  const [isOpeningService, setIsOpeningService] = useState(false);

  const confidence = useMemo(() => {
    if (!movie) return undefined;
    const favoriteGenreIds = getFavoriteGenreIds(favoritesQuery.data ?? []);
    return computeWatchConfidence(
      movie,
      { time: time ?? "any", moods },
      favoriteGenreIds,
    );
  }, [movie, favoritesQuery.data, time, moods]);

  if (movieQuery.isLoading) {
    return (
      <div className="flex flex-1 flex-col gap-4 px-5 py-5">
        <Skeleton className="h-[42vh] min-h-64 w-full" />
        <Skeleton className="h-8 w-2/3" />
        <Skeleton className="h-24 w-full" />
      </div>
    );
  }

  if (!movie || !confidence) {
    return (
      <div className="flex flex-1 flex-col items-center justify-center gap-3 px-5 text-center">
        <p className="text-foreground text-lg font-semibold">Title not found</p>
        <p className="text-text-secondary text-sm">
          This one may have left the shortlist.
        </p>
        <Button onClick={() => router.push("/home")}>Back to Home</Button>
      </div>
    );
  }

  const primaryServiceId = movie.availableOn[0];
  const service = primaryServiceId
    ? getStreamingService(primaryServiceId)
    : undefined;
  const descriptors = resolveContentDescriptors(
    movie.contentDescriptors.filter(isDescriptorId),
  );

  function handleWatchClick() {
    if (!service || !movie) return;
    setIsOpeningService(true);
    showToast(`Opening in ${service.name}…`);
    markPendingFeedback(movie.id);
    setTimeout(() => setIsOpeningService(false), 900);
  }

  function handleBookmarkClick() {
    if (!movie) return;
    if (isSaved) {
      removeFromWatchlist(movie.id);
      showToast("Removed from Watchlist");
    } else {
      addToWatchlist(movie.id, null);
      showToast("Added to Watchlist");
    }
  }

  async function handleShareClick() {
    if (!movie) return;
    const shareData = {
      title: movie.title,
      text: `Check out ${movie.title} on MatchCut`,
      url: typeof window !== "undefined" ? window.location.href : undefined,
    };
    if (typeof navigator !== "undefined" && navigator.share) {
      try {
        await navigator.share(shareData);
      } catch {
        // user cancelled - no-op
      }
    } else if (typeof navigator !== "undefined" && navigator.clipboard) {
      await navigator.clipboard.writeText(shareData.url ?? "");
      showToast("Link copied");
    }
  }

  return (
    <div className="relative flex flex-1 flex-col overflow-hidden">
      <div
        className={cn(
          "absolute inset-x-0 top-0 z-20 flex h-14 items-center justify-between px-2 transition-colors duration-200",
          scrolled && "bg-background",
        )}
      >
        <button
          type="button"
          onClick={() => router.back()}
          aria-label="Back"
          className={cn(
            "flex size-11 items-center justify-center rounded-full transition-colors",
            scrolled
              ? "text-foreground hover:bg-surface-1"
              : "bg-black/30 text-white backdrop-blur-sm",
          )}
        >
          <ChevronLeft className="size-5" aria-hidden="true" />
        </button>

        {scrolled ? (
          <p className="text-foreground flex-1 truncate px-2 text-center text-[15px] font-semibold">
            {movie.title}
          </p>
        ) : (
          <div className="flex-1" />
        )}

        <button
          type="button"
          onClick={handleBookmarkClick}
          aria-label={isSaved ? "Remove from watchlist" : "Add to watchlist"}
          aria-pressed={isSaved}
          className={cn(
            "flex size-11 items-center justify-center rounded-full transition-colors",
            scrolled
              ? "text-foreground hover:bg-surface-1"
              : "bg-black/30 text-white backdrop-blur-sm",
          )}
        >
          <Bookmark
            className="size-5"
            fill={isSaved ? "currentColor" : "none"}
            aria-hidden="true"
          />
        </button>
      </div>

      <div
        className="flex-1 overflow-y-auto"
        onScroll={(event) => setScrolled(event.currentTarget.scrollTop > 40)}
      >
        <div className="mx-auto flex w-full max-w-5xl flex-col md:grid md:grid-cols-[minmax(0,280px)_1fr] md:gap-8 md:px-8 md:pt-8 lg:max-w-6xl">
          <div className="relative h-[42vh] min-h-64 overflow-hidden md:hidden">
            <motion.div
              className="absolute inset-0"
              animate={reduceMotion ? undefined : { scale: [1, 1.04, 1] }}
              transition={{ duration: 16, repeat: Infinity, ease: "easeInOut" }}
            >
              <MoviePoster
                movieId={movie.id}
                title={movie.title}
                posterPath={movie.backdropPath}
                variant="backdrop"
                className="h-full w-full"
                sizes="480px"
                priority
              />
            </motion.div>
            <div
              className="from-background via-background/50 absolute inset-0 bg-gradient-to-t to-transparent"
              aria-hidden="true"
            />
            <div className="absolute inset-x-0 bottom-0 flex flex-col gap-1 px-5 pb-5">
              <h1
                className="text-[28px] leading-tight font-bold text-white"
                style={{ textShadow: "0 1px 8px rgba(0,0,0,0.5)" }}
              >
                {movie.title}
              </h1>
              <p className="text-sm text-white/85">
                {movie.releaseYear ?? "TBA"} · {formatRuntime(movie.runtimeMinutes)} ·{" "}
                {formatGenreNames(movie.genres)}
              </p>
            </div>
          </div>

          <div className="hidden md:block">
            <MoviePoster
              movieId={movie.id}
              title={movie.title}
              posterPath={movie.posterPath}
              className="w-full rounded-xl shadow-2xl"
              sizes="280px"
              priority
            />
          </div>

          <div className="flex flex-col gap-6 px-5 py-5 md:px-0 md:py-8">
            <div className="hidden flex-col gap-2 md:flex">
              <h1 className="text-foreground text-4xl leading-tight font-bold">
                {movie.title}
              </h1>
              <p className="text-text-secondary text-sm">
                {movie.releaseYear ?? "TBA"} · {formatRuntime(movie.runtimeMinutes)} ·{" "}
                {formatGenreNames(movie.genres, 4)}
              </p>
            </div>

            <div className="flex items-center gap-3">
              <Button
                size="lg"
                className="flex-1 md:max-w-xs"
                onClick={handleWatchClick}
                disabled={!service}
              >
                {isOpeningService ? (
                  "Opening…"
                ) : service ? (
                  <>
                    <span
                      className="flex size-6 items-center justify-center rounded-full bg-white/20 text-xs font-bold"
                      aria-hidden="true"
                    >
                      {service.monogram}
                    </span>
                    Watch on {service.name}
                  </>
                ) : (
                  "No longer available"
                )}
              </Button>
              <button
                type="button"
                onClick={handleShareClick}
                aria-label="Share"
                className="bg-surface-1 hover:bg-surface-2 flex size-11 shrink-0 items-center justify-center rounded-full transition-colors"
              >
                <Share2 className="text-foreground size-5" aria-hidden="true" />
              </button>
            </div>

            <ScoreBreakdown confidence={confidence} />

            <div className="flex flex-col gap-6 lg:grid lg:grid-cols-2 lg:gap-8">
              <section className="flex flex-col gap-2">
                <h2 className="text-foreground text-lg font-semibold">Synopsis</h2>
                <p className="text-foreground/90 text-[15px] leading-relaxed">
                  {movie.overview || "No synopsis yet."}
                </p>
              </section>

              {descriptors.length > 0 ? (
                <section className="flex flex-col gap-3">
                  <h2 className="text-foreground text-lg font-semibold">
                    What to know
                  </h2>
                  <div className="flex flex-col gap-3">
                    {descriptors.map((descriptor) => {
                      const Icon = DESCRIPTOR_ICONS[descriptor.id];
                      return (
                        <div
                          key={descriptor.id}
                          className="text-text-secondary flex items-center gap-2 text-sm"
                        >
                          <Icon
                            className="size-4 shrink-0"
                            strokeWidth={1.5}
                            aria-hidden="true"
                          />
                          {descriptor.label}
                        </div>
                      );
                    })}
                  </div>
                </section>
              ) : null}
            </div>

            {movie.cast.length > 0 ? (
              <section className="flex flex-col gap-3">
                <h2 className="text-foreground text-lg font-semibold">Cast</h2>
                <div className="no-scrollbar -mx-5 flex gap-4 overflow-x-auto px-5 md:mx-0 md:flex-wrap md:px-0">
                  {movie.cast.map((member) => (
                    <div
                      key={member.id}
                      className="flex w-16 shrink-0 flex-col items-center gap-1.5 text-center"
                    >
                      <Avatar
                        name={member.name}
                        color={getAvatarColor(member.name)}
                        size={48}
                      />
                      <p className="text-foreground w-full truncate text-[11px] font-medium">
                        {member.name}
                      </p>
                      <p className="text-text-secondary w-full truncate text-[10px]">
                        {member.character}
                      </p>
                    </div>
                  ))}
                </div>
              </section>
            ) : null}
          </div>
        </div>
      </div>
    </div>
  );
}
