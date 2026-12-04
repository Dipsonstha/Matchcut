"use client";

import { create } from "zustand";
import { createJSONStorage, persist } from "zustand/middleware";

import type { StreamingServiceId } from "@/types/matchcut";

interface UserState {
  hasOnboarded: boolean;
  subscribedServices: StreamingServiceId[];
  favoriteMovieIds: string[];
  name: string;
  hasHydrated: boolean;
  toggleService: (id: StreamingServiceId) => void;
  toggleFavoriteMovie: (id: string) => void;
  completeOnboarding: () => void;
  resetOnboarding: () => void;
  setName: (name: string) => void;
  setHasHydrated: (value: boolean) => void;
}

export const useUserStore = create<UserState>()(
  persist(
    (set) => ({
      hasOnboarded: false,
      subscribedServices: [],
      favoriteMovieIds: [],
      name: "Olivia",
      hasHydrated: false,

      toggleService: (id) =>
        set((state) => ({
          subscribedServices: state.subscribedServices.includes(id)
            ? state.subscribedServices.filter((service) => service !== id)
            : [...state.subscribedServices, id],
        })),

      toggleFavoriteMovie: (id) =>
        set((state) => ({
          favoriteMovieIds: state.favoriteMovieIds.includes(id)
            ? state.favoriteMovieIds.filter((movieId) => movieId !== id)
            : [...state.favoriteMovieIds, id],
        })),

      completeOnboarding: () => set({ hasOnboarded: true }),

      resetOnboarding: () =>
        set({
          hasOnboarded: false,
          subscribedServices: [],
          favoriteMovieIds: [],
        }),

      setName: (name) => set({ name: name.trim() || "Olivia" }),

      setHasHydrated: (value) => set({ hasHydrated: value }),
    }),
    {
      name: "matchcut-user",
      storage: createJSONStorage(() => localStorage),
      partialize: (state) => ({
        hasOnboarded: state.hasOnboarded,
        subscribedServices: state.subscribedServices,
        favoriteMovieIds: state.favoriteMovieIds,
        name: state.name,
      }),
      onRehydrateStorage: () => (state) => {
        state?.setHasHydrated(true);
      },
    },
  ),
);
