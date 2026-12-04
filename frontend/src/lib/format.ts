import type { Genre } from "@/types/movie";

export function formatRuntime(minutes: number | null): string {
  if (minutes === null) return "Runtime TBA";
  const hours = Math.floor(minutes / 60);
  const mins = minutes % 60;
  if (hours === 0) return `${mins}m`;
  if (mins === 0) return `${hours}h`;
  return `${hours}h ${mins}m`;
}

export function formatGenreNames(genres: Genre[], max = 2): string {
  return genres
    .slice(0, max)
    .map((genre) => genre.name)
    .join(" · ");
}

const DAY_MS = 86_400_000;

export function daysUntil(isoDate: string): number {
  const diffMs = new Date(isoDate).getTime() - Date.now();
  return Math.ceil(diffMs / DAY_MS);
}

const URGENT_THRESHOLD_DAYS = 3;

export function isLeavingSoonUrgent(isoDate: string): boolean {
  return daysUntil(isoDate) <= URGENT_THRESHOLD_DAYS;
}

/** Matches the design spec's copy split: urgent titles read "Leaving in N
 * days", everything else reads "N days left". */
export function formatLeavingLabel(isoDate: string): string {
  const days = Math.max(0, daysUntil(isoDate));
  if (isLeavingSoonUrgent(isoDate)) {
    if (days <= 0) return "Leaving today";
    if (days === 1) return "Leaving tomorrow";
    return `Leaving in ${days} days`;
  }
  return `${days} days left`;
}
