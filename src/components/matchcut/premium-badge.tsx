import { cn } from "@/lib/utils";

/** Ties "premium" to the same warm accent used for confidence, reinforcing
 * that paying unlocks more trustworthy/nuanced decisions, not just features. */
export function PremiumBadge({ className }: { className?: string }) {
  return (
    <span
      className={cn(
        "rounded-pill bg-signal-amber/15 text-signal-amber inline-flex items-center px-2.5 py-0.5 text-xs font-bold",
        className,
      )}
    >
      Plus
    </span>
  );
}
