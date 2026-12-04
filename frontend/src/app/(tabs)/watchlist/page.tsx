"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { AnimatePresence, motion } from "framer-motion";
import { Bookmark } from "lucide-react";

import { SegmentedControl } from "@/components/matchcut/segmented-control";
import { WatchlistRow } from "@/components/matchcut/watchlist-row";
import { Button } from "@/components/ui/button";
import { Skeleton } from "@/components/ui/skeleton";
import { useMoviesByIds } from "@/lib/queries/movies";
import { daysUntil, isLeavingSoonUrgent } from "@/lib/format";
import { useWatchlistStore } from "@/store/watchlist-store";

type FilterValue = "all" | "leaving-soon";

const FILTER_OPTIONS: { value: FilterValue; label: string }[] = [
  { value: "all", label: "All" },
  { value: "leaving-soon", label: "Leaving soon" },
];

export default function WatchlistPage() {
  const router = useRouter();
  const entries = useWatchlistStore((state) => state.entries);
  const removeEntry = useWatchlistStore((state) => state.remove);
  const [filter, setFilter] = useState<FilterValue>("all");

  const moviesQuery = useMoviesByIds(entries.map((entry) => entry.movieId));
  const movieById = new Map(
    (moviesQuery.data ?? []).map((movie) => [movie.id, movie]),
  );

  const sortedEntries = [...entries].sort((a, b) => {
    const aDays = a.leavingOn
      ? daysUntil(a.leavingOn)
      : Number.POSITIVE_INFINITY;
    const bDays = b.leavingOn
      ? daysUntil(b.leavingOn)
      : Number.POSITIVE_INFINITY;
    return aDays - bDays;
  });

  const hasLeavingSoon = entries.some(
    (entry) => entry.leavingOn && isLeavingSoonUrgent(entry.leavingOn),
  );
  const visibleEntries =
    filter === "leaving-soon"
      ? sortedEntries.filter(
          (entry) => entry.leavingOn && isLeavingSoonUrgent(entry.leavingOn),
        )
      : sortedEntries;

  if (entries.length === 0) {
    return (
      <div className="flex flex-1 flex-col">
        <WatchlistHeader count={0} />
        <div className="flex flex-1 flex-col items-center justify-center gap-4 px-8 text-center">
          <div className="bg-surface-1 flex size-16 items-center justify-center rounded-full">
            <Bookmark
              className="text-text-secondary size-7"
              strokeWidth={1.5}
            />
          </div>
          <div className="flex flex-col gap-1">
            <p className="text-foreground text-base font-semibold">
              Nothing saved yet
            </p>
            <p className="text-text-secondary text-sm">
              Bookmark a title from its details page to save it here.
            </p>
          </div>
          <Button onClick={() => router.push("/home")}>Back to Home</Button>
        </div>
      </div>
    );
  }

  return (
    <div className="mx-auto flex w-full max-w-4xl flex-1 flex-col gap-4 px-5 pt-4 pb-6 lg:max-w-5xl lg:px-8">
      <WatchlistHeader count={entries.length} />

      {hasLeavingSoon ? (
        <SegmentedControl
          options={FILTER_OPTIONS}
          value={filter}
          onChange={setFilter}
        />
      ) : null}

      <div className="flex flex-col gap-3 lg:grid lg:grid-cols-2 lg:gap-4">
        {moviesQuery.isLoading
          ? Array.from({ length: Math.min(entries.length, 4) }).map((_, index) => (
              <Skeleton key={index} className="h-24 w-full rounded-lg" />
            ))
          : (
              <AnimatePresence initial={false}>
                {visibleEntries.map((entry) => {
                  const movie = movieById.get(entry.movieId);
                  if (!movie) return null;
                  return (
                    <motion.div
                      key={entry.movieId}
                      exit={{ height: 0, opacity: 0, marginBottom: 0 }}
                      transition={{ duration: 0.25, ease: "easeIn" }}
                      style={{ overflow: "hidden" }}
                    >
                      <WatchlistRow
                        entry={entry}
                        movie={movie}
                        onRemove={() => removeEntry(entry.movieId)}
                      />
                    </motion.div>
                  );
                })}
              </AnimatePresence>
            )}
      </div>
    </div>
  );
}

function WatchlistHeader({ count }: { count: number }) {
  return (
    <div className="flex flex-col gap-0.5 pt-2">
      <h1 className="text-foreground text-2xl font-semibold">Watchlist</h1>
      <p className="text-text-secondary text-sm">
        {count} {count === 1 ? "title" : "titles"} saved
      </p>
    </div>
  );
}
