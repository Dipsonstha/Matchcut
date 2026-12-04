import { Clock } from "lucide-react";

import { formatLeavingLabel, isLeavingSoonUrgent } from "@/lib/format";
import { cn } from "@/lib/utils";

interface UrgencyTagProps {
  leavingOn: string;
  className?: string;
}

/** Red is reserved app-wide for true urgency (leaving <= 3 days). */
export function UrgencyTag({ leavingOn, className }: UrgencyTagProps) {
  const urgent = isLeavingSoonUrgent(leavingOn);

  return (
    <span
      className={cn(
        "rounded-pill inline-flex items-center gap-1 px-2 py-0.5 text-xs font-bold",
        urgent
          ? "bg-signal-red/15 text-signal-red"
          : "bg-surface-2 text-text-secondary",
        className,
      )}
    >
      <Clock className="size-3" aria-hidden="true" />
      {formatLeavingLabel(leavingOn)}
    </span>
  );
}
