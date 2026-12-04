"use client";

import { Check } from "lucide-react";
import { motion } from "framer-motion";

import { MoviePoster } from "@/components/matchcut/movie-poster";
import { cn } from "@/lib/utils";
import type { MovieSummary } from "@/types/movie";

interface PosterTileProps {
  movie: MovieSummary;
  selected: boolean;
  onToggle: () => void;
}

export function PosterTile({ movie, selected, onToggle }: PosterTileProps) {
  return (
    <button
      type="button"
      role="checkbox"
      aria-checked={selected}
      aria-label={`${movie.title}, ${selected ? "selected" : "not selected"}`}
      onClick={onToggle}
      className="relative overflow-hidden rounded-md text-left"
    >
      <MoviePoster
        movieId={movie.id}
        title={movie.title}
        posterPath={movie.posterPath}
        variant="poster"
        sizes="150px"
        className={cn(
          "transition-[outline]",
          selected && "outline-brand-violet outline-3 -outline-offset-3",
        )}
      />

      <div
        className={cn(
          "absolute inset-0 bg-gradient-to-t from-black/80 via-black/0 to-black/0 transition-colors",
          selected && "bg-black/20",
        )}
        aria-hidden="true"
      />

      <span
        className={cn(
          "absolute bottom-1.5 left-1.5 truncate text-[11px] font-medium text-white",
          selected ? "right-8" : "right-1.5",
        )}
      >
        {movie.title}
      </span>

      {selected ? (
        <motion.span
          initial={{ scale: 0 }}
          animate={{ scale: 1 }}
          transition={{ type: "spring", duration: 0.25, bounce: 0.5 }}
          className="bg-brand-violet absolute right-1.5 bottom-1.5 flex size-6 items-center justify-center rounded-full"
        >
          <Check className="size-3.5 text-white" strokeWidth={3} />
        </motion.span>
      ) : null}
    </button>
  );
}
