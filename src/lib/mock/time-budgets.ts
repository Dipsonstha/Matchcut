import type { TimeBudgetOption } from "@/types/matchcut";

export const TIME_BUDGETS: TimeBudgetOption[] = [
  { id: "30min", label: "30 min", targetMinutes: 40 },
  { id: "1hr", label: "1 hour", targetMinutes: 60 },
  { id: "2hr", label: "2 hours", targetMinutes: 120 },
  { id: "any", label: "Any", targetMinutes: null },
];

const TIME_BUDGET_BY_ID = new Map(
  TIME_BUDGETS.map((option) => [option.id, option]),
);

export function getTimeBudget(id: TimeBudgetOption["id"]): TimeBudgetOption {
  const option = TIME_BUDGET_BY_ID.get(id);
  if (!option) {
    throw new Error(`Unknown time budget id: ${id}`);
  }
  return option;
}
