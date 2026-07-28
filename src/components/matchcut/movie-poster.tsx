import Image from "next/image";

import { getMonogram, getPosterTheme } from "@/lib/matchcut/poster-theme";
import { cn } from "@/lib/utils";

interface MoviePosterProps {
  movieId: number;
  title: string;
  posterPath?: string | null;
  variant?: "poster" | "backdrop";
  className?: string;
  sizes?: string;
  priority?: boolean;
}

/**
 * Renders a real image once a title carries a resolvable `posterPath` (the
 * shape TMDb returns); otherwise falls back to a deterministic generated
 * gradient + monogram so the UI never shows a broken image while running on
 * mock data.
 */
export function MoviePoster({
  movieId,
  title,
  posterPath,
  variant = "poster",
  className,
  sizes = "200px",
  priority = false,
}: MoviePosterProps) {
  const aspectClass = variant === "poster" ? "aspect-[2/3]" : "aspect-video";

  if (posterPath) {
    return (
      <div className={cn("relative overflow-hidden", aspectClass, className)}>
        <Image
          src={posterPath}
          alt={title}
          fill
          sizes={sizes}
          priority={priority}
          className="object-cover"
        />
      </div>
    );
  }

  const { from, to } = getPosterTheme(movieId);

  return (
    <div
      className={cn(
        "relative flex items-center justify-center overflow-hidden",
        aspectClass,
        className,
      )}
      style={{ background: `linear-gradient(160deg, ${from}, ${to})` }}
      role="img"
      aria-label={`${title} poster art`}
    >
      <span
        className={cn(
          "font-bold text-white/15 select-none",
          variant === "poster" ? "text-4xl" : "text-8xl",
        )}
        aria-hidden="true"
      >
        {getMonogram(title)}
      </span>
    </div>
  );
}
