"use client";

import { useState } from "react";
import { useRouter } from "next/navigation";
import { Bell, ChevronRight, UsersRound } from "lucide-react";
import { motion } from "framer-motion";

import { SelectableChip } from "@/components/matchcut/selectable-chip";
import { Avatar } from "@/components/ui/avatar";
import { Button } from "@/components/ui/button";
import { MOODS } from "@/lib/mock/moods";
import { TIME_BUDGETS } from "@/lib/mock/time-budgets";
import { useRecommendationStore } from "@/store/recommendation-store";
import { useSettingsStore } from "@/store/settings-store";
import { useUserStore } from "@/store/user-store";
import type { TimeBudgetId } from "@/types/matchcut";

export default function HomePage() {
  const router = useRouter();
  const name = useUserStore((state) => state.name);
  const autoAdvance = useSettingsStore((state) => state.autoAdvance);

  const time = useRecommendationStore((state) => state.time);
  const moods = useRecommendationStore((state) => state.moods);
  const setTime = useRecommendationStore((state) => state.setTime);
  const toggleMood = useRecommendationStore((state) => state.toggleMood);

  const [confirming, setConfirming] = useState(false);

  function handleSelectTime(id: TimeBudgetId) {
    setTime(id);
    if (!autoAdvance) return;
    setConfirming(true);
    setTimeout(() => router.push("/results"), 400);
  }

  return (
    <div className="relative mx-auto flex w-full max-w-3xl flex-col gap-8 px-5 pt-4 pb-8 lg:px-8">
      {confirming ? (
        <motion.div
          className="bg-brand-violet absolute top-0 left-0 z-10 h-0.5"
          initial={{ width: 0 }}
          animate={{ width: "100%" }}
          transition={{ duration: 0.25 }}
          aria-hidden="true"
        />
      ) : null}

      <header className="flex items-center justify-between">
        <div className="flex items-center gap-3">
          <Avatar name={name} size={32} />
          <p className="text-text-secondary text-[15px]">Hi, {name}</p>
        </div>
        <button
          type="button"
          aria-label="Notifications, unread"
          className="hover:bg-surface-1 relative flex size-11 items-center justify-center rounded-full transition-colors"
        >
          <Bell className="text-foreground size-[22px]" strokeWidth={1.5} />
          <span
            className="bg-signal-amber absolute top-2.5 right-2.5 size-2 rounded-full"
            aria-hidden="true"
          />
        </button>
      </header>

      <div className="flex flex-col gap-4">
        <h1 className="text-foreground text-[28px] leading-tight font-bold">
          How much time do you have?
        </h1>
        <div
          className="flex gap-2.5"
          role="radiogroup"
          aria-label="Time available"
        >
          {TIME_BUDGETS.map((option) => (
            <SelectableChip
              key={option.id}
              label={option.label}
              selected={time === option.id}
              onSelect={() => handleSelectTime(option.id)}
              fullWidth
              role="radio"
            />
          ))}
        </div>
        {!autoAdvance && time ? (
          <Button className="w-full" onClick={() => router.push("/results")}>
            Continue
          </Button>
        ) : null}
      </div>

      <div className="flex flex-col gap-3">
        <p className="text-text-secondary text-xs font-medium tracking-wide uppercase">
          What&rsquo;s the mood?
        </p>
        <div
          className="no-scrollbar -mx-5 flex gap-2 overflow-x-auto px-5"
          role="group"
          aria-label="Mood"
        >
          {MOODS.map((mood) => (
            <SelectableChip
              key={mood.id}
              label={mood.label}
              emoji={mood.emoji}
              selected={moods.includes(mood.id)}
              onSelect={() => toggleMood(mood.id)}
              role="checkbox"
              className="shrink-0"
            />
          ))}
        </div>
      </div>

      <button
        type="button"
        onClick={() => router.push("/group")}
        className="border-border-subtle bg-surface-1 flex items-center gap-3 rounded-lg border p-3 text-left"
      >
        <span className="bg-surface-2 flex size-10 shrink-0 items-center justify-center rounded-full">
          <UsersRound className="text-foreground size-6" strokeWidth={1.5} />
        </span>
        <span className="min-w-0 flex-1">
          <span className="text-foreground block text-[15px] font-semibold">
            Quick Pick with others
          </span>
          <span className="text-text-secondary block truncate text-xs">
            Decide together in under 2 minutes
          </span>
        </span>
        <ChevronRight
          className="text-text-secondary size-5 shrink-0"
          aria-hidden="true"
        />
      </button>
    </div>
  );
}
