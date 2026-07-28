"use client";

import { create } from "zustand";
import { createJSONStorage, persist } from "zustand/middleware";

import type { WatchlistEntry } from "@/types/matchcut";

const DAY_MS = 86_400_000;

function daysFromNow(days: number): string {
  return new Date(Date.now() + days * DAY_MS).toISOString();
}

/** Seeded so a fresh install matches the design reference; every entry
 * remains fully removable and the list behaves exactly like a real one. */
function createDefaultEntries(): WatchlistEntry[] {
  const addedAt = new Date().toISOString();
  return [
    { movieId: 101, addedAt, leavingOn: daysFromNow(2) }, // Past Lives
    { movieId: 103, addedAt, leavingOn: daysFromNow(12) }, // Aftersun
    { movieId: 102, addedAt, leavingOn: daysFromNow(4) }, // All of Us Strangers
    { movieId: 104, addedAt, leavingOn: daysFromNow(30) }, // The Holdovers
    { movieId: 105, addedAt, leavingOn: daysFromNow(8) }, // Poor Things
  ];
}

interface WatchlistState {
  entries: WatchlistEntry[];
  hasHydrated: boolean;
  add: (movieId: number, leavingOn?: string | null) => void;
  remove: (movieId: number) => void;
  isSaved: (movieId: number) => boolean;
  setHasHydrated: (value: boolean) => void;
}

export const useWatchlistStore = create<WatchlistState>()(
  persist(
    (set, get) => ({
      entries: createDefaultEntries(),
      hasHydrated: false,

      add: (movieId, leavingOn = null) =>
        set((state) => {
          if (state.entries.some((entry) => entry.movieId === movieId)) {
            return state;
          }
          return {
            entries: [
              ...state.entries,
              { movieId, addedAt: new Date().toISOString(), leavingOn },
            ],
          };
        }),

      remove: (movieId) =>
        set((state) => ({
          entries: state.entries.filter((entry) => entry.movieId !== movieId),
        })),

      isSaved: (movieId) =>
        get().entries.some((entry) => entry.movieId === movieId),

      setHasHydrated: (value) => set({ hasHydrated: value }),
    }),
    {
      name: "matchcut-watchlist",
      storage: createJSONStorage(() => localStorage),
      partialize: (state) => ({ entries: state.entries }),
      onRehydrateStorage: () => (state) => {
        state?.setHasHydrated(true);
      },
    },
  ),
);
