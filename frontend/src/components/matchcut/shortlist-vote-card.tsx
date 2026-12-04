"use client";

import { Check } from "lucide-react";
import { motion } from "framer-motion";

import { MoviePoster } from "@/components/matchcut/movie-poster";
import { cn } from "@/lib/utils";
import type { MovieSummary } from "@/types/movie";

interface ShortlistVoteCardProps {
  movie: MovieSummary;
  onVote: () => void;
  isMyVote: boolean;
  disabled: boolean;
  dimmed: boolean;
}

export function ShortlistVoteCard({
  movie,
  onVote,
  isMyVote,
  disabled,
  dimmed,
}: ShortlistVoteCardProps) {
  return (
    <button
      type="button"
      onClick={onVote}
      disabled={disabled}
      aria-pressed={isMyVote}
      aria-label={`Vote for ${movie.title}`}
      className={cn(
        "relative h-40 w-full overflow-hidden rounded-lg text-left transition-opacity",
        dimmed && "opacity-40",
      )}
    >
      <MoviePoster
        movieId={movie.id}
        title={movie.title}
        posterPath={movie.backdropPath ?? movie.posterPath}
        variant="backdrop"
        className="h-full w-full"
        sizes="480px"
      />
      <div
        className="absolute inset-0 bg-gradient-to-t from-black/80 via-black/10 to-transparent"
        aria-hidden="true"
      />
      <p
        className="absolute right-4 bottom-3 left-4 text-lg font-bold text-white"
        style={{ textShadow: "0 1px 6px rgba(0,0,0,0.6)" }}
      >
        {movie.title}
      </p>

      {isMyVote ? (
        <motion.span
          initial={{ scale: 0 }}
          animate={{ scale: 1 }}
          transition={{ type: "spring", duration: 0.25, bounce: 0.5 }}
          className="bg-brand-violet absolute top-3 right-3 flex size-7 items-center justify-center rounded-full"
        >
          <Check className="size-4 text-white" strokeWidth={3} />
        </motion.span>
      ) : null}
    </button>
  );
}
