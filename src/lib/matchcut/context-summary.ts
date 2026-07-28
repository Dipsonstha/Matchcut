import { getMood } from "@/lib/mock/moods";
import { getTimeBudget } from "@/lib/mock/time-budgets";
import type { MoodId, TimeBudgetId } from "@/types/matchcut";

export function formatContextSummary(
  time: TimeBudgetId,
  moods: MoodId[],
): string {
  const timeLabel = getTimeBudget(time).label;
  if (moods.length === 0) return `${timeLabel} · Surprise me`;
  const moodLabel = moods.map((id) => getMood(id).label).join(" + ");
  return `${timeLabel} · ${moodLabel}`;
}
