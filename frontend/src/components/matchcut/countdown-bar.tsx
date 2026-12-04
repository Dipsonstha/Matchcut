"use client";

import { motion } from "framer-motion";

import { cn } from "@/lib/utils";

const URGENT_THRESHOLD_SECONDS = 15;

interface CountdownBarProps {
  secondsLeft: number;
  totalSeconds: number;
}

export function CountdownBar({ secondsLeft, totalSeconds }: CountdownBarProps) {
  const urgent = secondsLeft <= URGENT_THRESHOLD_SECONDS;
  const percent = Math.max(
    0,
    Math.min(100, (secondsLeft / totalSeconds) * 100),
  );

  return (
    <div className="flex flex-col gap-1.5">
      <div className="bg-surface-2 rounded-pill h-1 w-full overflow-hidden">
        <motion.div
          className="rounded-pill h-full"
          animate={{
            width: `${percent}%`,
            backgroundColor: urgent
              ? "var(--signal-amber)"
              : "var(--brand-violet)",
          }}
          transition={{ duration: 0.3, ease: "linear" }}
        />
      </div>
      <p
        role="status"
        className={cn(
          "text-xs font-medium",
          urgent ? "text-signal-amber" : "text-text-secondary",
        )}
      >
        {secondsLeft} seconds left
      </p>
    </div>
  );
}
