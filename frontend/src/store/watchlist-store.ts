"use client";

import { create } from "zustand";
import { createJSONStorage, persist } from "zustand/middleware";

import type { WatchlistEntry } from "@/types/matchcut";

interface WatchlistState {
  entries: WatchlistEntry[];
  hasHydrated: boolean;
  add: (movieId: string, leavingOn?: string | null) => void;
  remove: (movieId: string) => void;
  isSaved: (movieId: string) => boolean;
  setHasHydrated: (value: boolean) => void;
}

export const useWatchlistStore = create<WatchlistState>()(
  persist(
    (set, get) => ({
      entries: [],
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
