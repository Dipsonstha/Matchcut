"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { Trash2 } from "lucide-react";
import { motion, type PanInfo } from "framer-motion";

import { MoviePoster } from "@/components/matchcut/movie-poster";
import { ServiceTag } from "@/components/matchcut/service-tag";
import { UrgencyTag } from "@/components/matchcut/urgency-tag";
import { formatRuntime } from "@/lib/format";
import type { WatchlistEntry } from "@/types/matchcut";
import type { MovieSummary } from "@/types/movie";

const REVEAL_WIDTH = 80;
const REVEAL_DRAG_THRESHOLD = -40;

interface WatchlistRowProps {
  entry: WatchlistEntry;
  movie: MovieSummary;
  onRemove: () => void;
}

export function WatchlistRow({ entry, movie, onRemove }: WatchlistRowProps) {
  const router = useRouter();
  const [isRevealed, setIsRevealed] = useState(false);
  const primaryServiceId = movie.availableOn[0];

  function handleDragEnd(
    _event: MouseEvent | TouchEvent | PointerEvent,
    info: PanInfo,
  ) {
    setIsRevealed(info.offset.x < REVEAL_DRAG_THRESHOLD);
  }

  function handleRowClick() {
    if (isRevealed) {
      setIsRevealed(false);
      return;
    }
    router.push(`/movie/${movie.slug}`);
  }

  return (
    <div className="relative overflow-hidden rounded-lg">
      <div className="bg-signal-red absolute inset-y-0 right-0 flex w-20 items-center justify-center">
        <button
          type="button"
          onClick={onRemove}
          aria-label={`Remove ${movie.title} from watchlist`}
          className="flex h-full w-full flex-col items-center justify-center gap-1 text-xs font-semibold text-white"
        >
          <Trash2 className="size-5" aria-hidden="true" />
          Remove
        </button>
      </div>

      <motion.div
        role="button"
        tabIndex={0}
        aria-label={`${movie.title}, ${formatRuntime(movie.runtimeMinutes)}`}
        drag="x"
        dragConstraints={{ left: -REVEAL_WIDTH, right: 0 }}
        dragElastic={0.15}
        dragMomentum={false}
        animate={{ x: isRevealed ? -REVEAL_WIDTH : 0 }}
        onDragEnd={handleDragEnd}
        onClick={handleRowClick}
        onKeyDown={(event) => {
          if (event.key === "Enter" || event.key === " ") {
            event.preventDefault();
            handleRowClick();
          }
        }}
        className="border-border-subtle bg-surface-1 relative flex h-24 cursor-pointer items-center gap-3 rounded-lg border p-3"
      >
        <MoviePoster
          movieId={movie.id}
          title={movie.title}
          posterPath={movie.posterPath}
          className="h-full w-16 shrink-0 rounded-sm"
          sizes="64px"
        />
        <div className="flex min-w-0 flex-1 flex-col gap-1.5">
          <p className="text-foreground truncate text-[15px] font-semibold">
            {movie.title}
          </p>
          <div className="flex items-center gap-2">
            <span className="text-text-secondary text-xs">
              {formatRuntime(movie.runtimeMinutes)}
            </span>
            {primaryServiceId ? (
              <ServiceTag serviceId={primaryServiceId} />
            ) : null}
          </div>
          {entry.leavingOn ? <UrgencyTag leavingOn={entry.leavingOn} /> : null}
        </div>
      </motion.div>
    </div>
  );
}
