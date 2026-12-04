"use client";

import { create } from "zustand";

import type { MoodId, TimeBudgetId } from "@/types/matchcut";

interface RecommendationContextState {
  time: TimeBudgetId | null;
  moods: MoodId[];
  setTime: (time: TimeBudgetId) => void;
  toggleMood: (mood: MoodId) => void;
  reset: () => void;
}

/**
 * Deliberately not persisted to localStorage - this is transient, per-session
 * context (the answer to "how much time do you have, right now"), not
 * durable user data.
 */
export const useRecommendationStore = create<RecommendationContextState>(
  (set) => ({
    time: null,
    moods: [],
    setTime: (time) => set({ time }),
    toggleMood: (mood) =>
      set((state) => ({
        moods: state.moods.includes(mood)
          ? state.moods.filter((id) => id !== mood)
          : [...state.moods, mood],
      })),
    reset: () => set({ time: null, moods: [] }),
  }),
);
