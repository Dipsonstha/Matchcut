import { cn } from "@/lib/utils";
import type { ConfidenceBand, WatchConfidenceScore } from "@/types/matchcut";

const BAND_STYLES: Record<ConfidenceBand, string> = {
  high: "bg-signal-green/15 text-signal-green",
  medium: "bg-signal-amber/15 text-signal-amber",
  low: "bg-signal-red/15 text-signal-red",
};

interface ConfidenceBadgeProps {
  score: WatchConfidenceScore;
  className?: string;
}

/** Confidence is never color-only: the numeric score always renders as text. */
export function ConfidenceBadge({ score, className }: ConfidenceBadgeProps) {
  return (
    <span
      className={cn(
        "rounded-pill inline-flex items-center gap-1 px-2.5 py-1 text-xs font-bold",
        BAND_STYLES[score.band],
        className,
      )}
    >
      <span className="size-1.5 rounded-full bg-current" aria-hidden="true" />
      {score.overall}%
    </span>
  );
}
