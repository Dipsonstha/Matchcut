"use client";

import { useState } from "react";
import { AnimatePresence, motion } from "framer-motion";
import { ChevronDown, Clock, Sparkles, Users } from "lucide-react";
import type { LucideIcon } from "lucide-react";

import { cn } from "@/lib/utils";
import type { WatchConfidenceScore } from "@/types/matchcut";

interface ScoreBreakdownProps {
  confidence: WatchConfidenceScore;
}

export function ScoreBreakdown({ confidence }: ScoreBreakdownProps) {
  const [expanded, setExpanded] = useState(false);

  return (
    <div className="border-border-subtle bg-surface-1 rounded-lg border p-4">
      <button
        type="button"
        onClick={() => setExpanded((value) => !value)}
        aria-expanded={expanded}
        className="flex w-full items-center justify-between"
      >
        <span className="flex items-baseline gap-2">
          <span className="text-brand-violet text-2xl font-bold">
            {confidence.overall}%
          </span>
          <span className="text-text-secondary text-sm">match</span>
        </span>
        <span className="text-brand-violet flex items-center gap-1 text-sm font-semibold">
          Why this score
          <ChevronDown
            className={cn(
              "size-4 transition-transform duration-200",
              expanded && "rotate-180",
            )}
            aria-hidden="true"
          />
        </span>
      </button>

      <AnimatePresence initial={false}>
        {expanded ? (
          <motion.div
            initial={{ height: 0, opacity: 0 }}
            animate={{ height: "auto", opacity: 1 }}
            exit={{ height: 0, opacity: 0 }}
            transition={{ duration: 0.2, ease: "easeOut" }}
            className="overflow-hidden"
          >
            <div className="mt-4 flex flex-col gap-3">
              <ScoreRow
                icon={Sparkles}
                label="Taste match"
                value={confidence.tasteMatch}
                color="var(--brand-violet)"
              />
              <ScoreRow
                icon={Users}
                label="Completion rate"
                value={confidence.completionRate}
                color="var(--signal-green)"
              />
              <ScoreRow
                icon={Clock}
                label="Runtime fit"
                value={confidence.runtimeFit}
                color="var(--signal-amber)"
              />
            </div>
          </motion.div>
        ) : null}
      </AnimatePresence>
    </div>
  );
}

interface ScoreRowProps {
  icon: LucideIcon;
  label: string;
  value: number;
  color: string;
}

function ScoreRow({ icon: Icon, label, value, color }: ScoreRowProps) {
  return (
    <div
      className="flex items-center gap-3"
      role="meter"
      aria-valuenow={value}
      aria-valuemin={0}
      aria-valuemax={100}
      aria-label={label}
    >
      <Icon
        className="text-text-secondary size-4 shrink-0"
        strokeWidth={1.5}
        aria-hidden="true"
      />
      <span className="text-text-secondary w-28 shrink-0 text-xs">{label}</span>
      <div className="bg-surface-2 rounded-pill h-1 flex-1 overflow-hidden">
        <motion.div
          className="rounded-pill h-full"
          style={{ backgroundColor: color }}
          initial={{ width: 0 }}
          animate={{ width: `${value}%` }}
          transition={{ duration: 0.4, ease: "easeOut" }}
        />
      </div>
      <span className="text-foreground w-9 shrink-0 text-right text-xs font-semibold">
        {value}%
      </span>
    </div>
  );
}
